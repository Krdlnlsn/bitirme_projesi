using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Microsoft.ML;
using Microsoft.ML.Data;
using PlantPlusChatbot.Api.Models;

namespace BenchmarkTool
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== PlantPlus ML.NET Performance Benchmark ===");
            
            var mlContext = new MLContext(seed: 42);
            string dataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "PlantPlusChatbot.Api", "Data", "training_data_augmented.csv");
            
            if (!File.Exists(dataPath))
            {
                // Try alternate path if not running from bin
                dataPath = Path.Combine(Directory.GetCurrentDirectory(), "PlantPlusChatbot.Api", "Data", "training_data_augmented.csv");
            }

            if (!File.Exists(dataPath))
            {
                Console.WriteLine($"Error: Training data not found at {dataPath}");
                return;
            }

            var dataView = mlContext.Data.LoadFromTextFile<IntentInputData>(
                dataPath,
                hasHeader: true,
                separatorChar: ',');

            // --- 1. Train Model for Latency Test ---
            Console.WriteLine("Training model for latency and throughput tests...");
            var pipeline = GetPipeline(mlContext);
            var model = pipeline.Fit(dataView);
            var engine = mlContext.Model.CreatePredictionEngine<IntentInputData, IntentPrediction>(model);

            // --- 2. Measure Latency & Throughput ---
            Console.WriteLine("Measuring Latency & Throughput...");
            int warmupCount = 100;
            int testCount = 1000;
            var sampleText = "Domates yapraklarım neden sarardı?";

            // Warmup
            for (int i = 0; i < warmupCount; i++)
            {
                engine.Predict(new IntentInputData { Text = sampleText });
            }

            var sw = Stopwatch.StartNew();
            for (int i = 0; i < testCount; i++)
            {
                engine.Predict(new IntentInputData { Text = sampleText });
            }
            sw.Stop();

            double avgLatency = sw.Elapsed.TotalMilliseconds / testCount;
            double throughput = testCount / sw.Elapsed.TotalSeconds;

            // --- 3. Measure RAM Usage ---
            long ramUsage = Process.GetCurrentProcess().WorkingSet64 / (1024 * 1024);

            // --- 4. Detailed Per-Class Metrics ---
            Console.WriteLine("Calculating detailed per-class metrics (5-fold CV)...");
            var cvResults = mlContext.MulticlassClassification.CrossValidate(dataView, pipeline, numberOfFolds: 5);
            
            var classNames = new[] { "NEDEN_ANALIZI", "COZUM", "DURUM_DEGERLENDIRME", "MUDAHALE_ILAC", "ONLEM" };
            var perClassMetrics = new List<PerClassResult>();

            for (int i = 0; i < classNames.Length; i++)
            {
                var idx = i;
                perClassMetrics.Add(new PerClassResult
                {
                    Name = classNames[idx],
                    Precision = cvResults.Average(r => r.Metrics.ConfusionMatrix.PerClassPrecision[idx]),
                    Recall = cvResults.Average(r => r.Metrics.ConfusionMatrix.PerClassRecall[idx]),
                    F1 = cvResults.Average(r => {
                        var p = r.Metrics.ConfusionMatrix.PerClassPrecision[idx];
                        var r_val = r.Metrics.ConfusionMatrix.PerClassRecall[idx];
                        return (p + r_val) > 0 ? 2 * (p * r_val) / (p + r_val) : 0;
                    })
                });
            }

            // --- 5. Report Results ---
            Console.WriteLine("\n--- Technical Performance Summary ---");
            Console.WriteLine($"Avg Latency:    {avgLatency:F4} ms");
            Console.WriteLine($"Throughput:     {throughput:F0} requests/sec");
            Console.WriteLine($"RAM Footprint:  {ramUsage} MB");
            Console.WriteLine($"Total Accuracy: {cvResults.Average(r => r.Metrics.MicroAccuracy):P2}");

            Console.WriteLine("\n--- Detailed Class Metrics ---");
            Console.WriteLine($"{"Class",-20} | {"Precision",-10} | {"Recall",-10} | {"F1-Score",-10}");
            Console.WriteLine(new string('-', 60));
            foreach (var m in perClassMetrics)
            {
                Console.WriteLine($"{m.Name,-20} | {m.Precision,-10:P2} | {m.Recall,-10:P2} | {m.F1,-10:P2}");
            }
        }

        static IEstimator<ITransformer> GetPipeline(MLContext mlContext)
        {
            var stopWords = new[] { "ve", "veya", "için", "bu", "şu", "o", "mı", "mi", "mısın", "misin", "bir", "ile", "ise", "da", "de" };

            return mlContext.Transforms.Conversion.MapValueToKey("Label", "Label")
                .Append(mlContext.Transforms.Text.FeaturizeText(
                    outputColumnName: "Features",
                    options: new Microsoft.ML.Transforms.Text.TextFeaturizingEstimator.Options
                    {
                        WordFeatureExtractor = new Microsoft.ML.Transforms.Text.WordBagEstimator.Options { NgramLength = 3, UseAllLengths = true },
                        StopWordsRemoverOptions = new Microsoft.ML.Transforms.Text.CustomStopWordsRemovingEstimator.Options { StopWords = stopWords },
                        KeepNumbers = false, KeepPunctuations = false
                    },
                    inputColumnNames: "Text"))
                .AppendCacheCheckpoint(mlContext)
                .Append(mlContext.MulticlassClassification.Trainers.OneVersusAll(
                    mlContext.BinaryClassification.Trainers.AveragedPerceptron(labelColumnName: "Label", featureColumnName: "Features")))
                .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));
        }

        class PerClassResult
        {
            public string Name { get; set; } = "";
            public double Precision { get; set; }
            public double Recall { get; set; }
            public double F1 { get; set; }
        }
    }
}
