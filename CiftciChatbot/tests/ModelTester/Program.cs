using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.ML;
using Microsoft.ML.Data;
using PlantPlusChatbot.Api.Models;

namespace ModelTester
{
    class Program
    {
        static void Main(string[] args)
        {
            var mlContext = new MLContext(seed: 42);
            string dataPath = Path.Combine(Directory.GetCurrentDirectory(), "PlantPlusChatbot.Api", "Data", "training_data_augmented.csv");

            if (!File.Exists(dataPath))
            {
                Console.WriteLine($"Data not found at: {dataPath}");
                return;
            }

            var dataView = mlContext.Data.LoadFromTextFile<IntentInputData>(
                dataPath,
                hasHeader: true,
                separatorChar: ',');

            Console.WriteLine("=== ML.NET Intent Model Optimization Test ===");
            Console.WriteLine($"Dataset size: {mlContext.Data.CreateEnumerable<IntentInputData>(dataView, reuseRowObject: false).Count()} rows");
            Console.WriteLine();

            // Run experiments
            RunExperiment(mlContext, dataView, "Baseline (v5.3 - No N-Grams)", 1, false);
            RunExperiment(mlContext, dataView, "Iteration 1: N-Grams (1-3)", 3, false);
            RunExperiment(mlContext, dataView, "Iteration 2: N-Grams (1-3) + StopWords", 3, true);
            RunExperiment(mlContext, dataView, "Iteration 3: SDCA + L1/L2 + N-Grams", 3, true, l1: 0.01f, l2: 0.01f);
            RunExperimentLbfgs(mlContext, dataView, "Iteration 4: L-BFGS + N-Grams", 3, true);
            RunExperimentAvgPerceptron(mlContext, dataView, "Iteration 5: Avg Perceptron OVA", 3, true);
            RunExperimentNaiveBayes(mlContext, dataView, "Iteration 6: Naive Bayes", 3, true);
        }

        static void RunExperimentAvgPerceptron(MLContext mlContext, IDataView data, string name, int ngram, bool useStopWords)
        {
            Console.WriteLine($"--- Running Experiment: {name} ---");
            var stopWords = new[] { "ve", "veya", "için", "bu", "şu", "o", "mı", "mi", "mısın", "misin", "bir", "ile", "ise", "da", "de" };

            var pipeline = mlContext.Transforms.Conversion.MapValueToKey("Label", "Label")
                .Append(mlContext.Transforms.Text.FeaturizeText(
                    outputColumnName: "Features",
                    options: new Microsoft.ML.Transforms.Text.TextFeaturizingEstimator.Options
                    {
                        WordFeatureExtractor = new Microsoft.ML.Transforms.Text.WordBagEstimator.Options { NgramLength = ngram, UseAllLengths = true },
                        StopWordsRemoverOptions = useStopWords ? new Microsoft.ML.Transforms.Text.CustomStopWordsRemovingEstimator.Options { StopWords = stopWords } : null,
                        KeepNumbers = false, KeepPunctuations = false
                    },
                    inputColumnNames: "Text"))
                .AppendCacheCheckpoint(mlContext)
                .Append(mlContext.MulticlassClassification.Trainers.OneVersusAll(mlContext.BinaryClassification.Trainers.AveragedPerceptron(labelColumnName: "Label", featureColumnName: "Features")))
                .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            var cvResults = mlContext.MulticlassClassification.CrossValidate(data, pipeline, numberOfFolds: 5);
            Console.WriteLine($"Micro-Accuracy: {cvResults.Average(r => r.Metrics.MicroAccuracy):P2}");
            Console.WriteLine($"Macro-Accuracy: {cvResults.Average(r => r.Metrics.MacroAccuracy):P2}");
            Console.WriteLine();
        }

        static void RunExperimentNaiveBayes(MLContext mlContext, IDataView data, string name, int ngram, bool useStopWords)
        {
            Console.WriteLine($"--- Running Experiment: {name} ---");
            var stopWords = new[] { "ve", "veya", "için", "bu", "şu", "o", "mı", "mi", "mısın", "misin", "bir", "ile", "ise", "da", "de" };

            var pipeline = mlContext.Transforms.Conversion.MapValueToKey("Label", "Label")
                .Append(mlContext.Transforms.Text.FeaturizeText(
                    outputColumnName: "Features",
                    options: new Microsoft.ML.Transforms.Text.TextFeaturizingEstimator.Options
                    {
                        WordFeatureExtractor = new Microsoft.ML.Transforms.Text.WordBagEstimator.Options { NgramLength = ngram, UseAllLengths = true },
                        StopWordsRemoverOptions = useStopWords ? new Microsoft.ML.Transforms.Text.CustomStopWordsRemovingEstimator.Options { StopWords = stopWords } : null,
                        KeepNumbers = false, KeepPunctuations = false
                    },
                    inputColumnNames: "Text"))
                .AppendCacheCheckpoint(mlContext)
                .Append(mlContext.MulticlassClassification.Trainers.NaiveBayes(labelColumnName: "Label", featureColumnName: "Features"))
                .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            var cvResults = mlContext.MulticlassClassification.CrossValidate(data, pipeline, numberOfFolds: 5);
            Console.WriteLine($"Micro-Accuracy: {cvResults.Average(r => r.Metrics.MicroAccuracy):P2}");
            Console.WriteLine($"Macro-Accuracy: {cvResults.Average(r => r.Metrics.MacroAccuracy):P2}");
            Console.WriteLine();
        }

        static void RunExperimentLbfgs(MLContext mlContext, IDataView data, string name, int ngram, bool useStopWords)
        {
            Console.WriteLine($"--- Running Experiment: {name} ---");

            var stopWords = new[] { "ve", "veya", "için", "bu", "şu", "o", "mı", "mi", "mısın", "misin", "bir", "ile", "ise", "da", "de" };

            var pipeline = mlContext.Transforms.Conversion.MapValueToKey("Label", "Label")
                .Append(mlContext.Transforms.Text.FeaturizeText(
                    outputColumnName: "Features",
                    options: new Microsoft.ML.Transforms.Text.TextFeaturizingEstimator.Options
                    {
                        WordFeatureExtractor = new Microsoft.ML.Transforms.Text.WordBagEstimator.Options 
                        { 
                            NgramLength = ngram,
                            UseAllLengths = true 
                        },
                        StopWordsRemoverOptions = useStopWords ? new Microsoft.ML.Transforms.Text.CustomStopWordsRemovingEstimator.Options
                        {
                            StopWords = stopWords
                        } : null,
                        KeepNumbers = false,
                        KeepPunctuations = false
                    },
                    inputColumnNames: "Text"))
                .AppendCacheCheckpoint(mlContext)
                .Append(mlContext.MulticlassClassification.Trainers.LbfgsMaximumEntropy(
                    labelColumnName: "Label",
                    featureColumnName: "Features"))
                .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            var cvResults = mlContext.MulticlassClassification.CrossValidate(data, pipeline, numberOfFolds: 5);
            
            var microAcc = cvResults.Average(r => r.Metrics.MicroAccuracy);
            var macroAcc = cvResults.Average(r => r.Metrics.MacroAccuracy);
            var logLoss  = cvResults.Average(r => r.Metrics.LogLoss);

            Console.WriteLine($"Micro-Accuracy: {microAcc:P2}");
            Console.WriteLine($"Macro-Accuracy: {macroAcc:P2}");
            Console.WriteLine($"Log-Loss:       {logLoss:F4}");
            Console.WriteLine();
        }

        static void RunExperiment(MLContext mlContext, IDataView data, string name, int ngram, bool useStopWords, float l1 = 0, float l2 = 0)
        {
            Console.WriteLine($"--- Running Experiment: {name} ---");

            var stopWords = new[] { "ve", "veya", "için", "bu", "şu", "o", "mı", "mi", "mısın", "misin", "bir", "ile", "ise", "da", "de" };

            var pipeline = mlContext.Transforms.Conversion.MapValueToKey("Label", "Label")
                .Append(mlContext.Transforms.Text.FeaturizeText(
                    outputColumnName: "Features",
                    options: new Microsoft.ML.Transforms.Text.TextFeaturizingEstimator.Options
                    {
                        WordFeatureExtractor = new Microsoft.ML.Transforms.Text.WordBagEstimator.Options 
                        { 
                            NgramLength = ngram,
                            UseAllLengths = true 
                        },
                        StopWordsRemoverOptions = useStopWords ? new Microsoft.ML.Transforms.Text.CustomStopWordsRemovingEstimator.Options
                        {
                            StopWords = stopWords
                        } : null,
                        KeepNumbers = false,
                        KeepPunctuations = false
                    },
                    inputColumnNames: "Text"))
                .AppendCacheCheckpoint(mlContext)
                .Append(mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy(
                    labelColumnName: "Label",
                    featureColumnName: "Features",
                    l1Regularization: l1 > 0 ? l1 : null,
                    l2Regularization: l2 > 0 ? l2 : null,
                    maximumNumberOfIterations: 300))
                .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            var cvResults = mlContext.MulticlassClassification.CrossValidate(data, pipeline, numberOfFolds: 5);
            
            var microAcc = cvResults.Average(r => r.Metrics.MicroAccuracy);
            var macroAcc = cvResults.Average(r => r.Metrics.MacroAccuracy);
            var logLoss  = cvResults.Average(r => r.Metrics.LogLoss);

            Console.WriteLine($"Micro-Accuracy: {microAcc:P2}");
            Console.WriteLine($"Macro-Accuracy: {macroAcc:P2}");
            Console.WriteLine($"Log-Loss:       {logLoss:F4}");
            Console.WriteLine();
        }
    }
}
