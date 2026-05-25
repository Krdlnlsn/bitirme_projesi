using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms.Onnx;
using AgricultureChatbot.Domain.Models;

namespace AgricultureChatbot.Infrastructure.ML
{
    public class ModelInput
    {
        [ColumnName("input")]
        [VectorType(1, 224, 224, 3)]
        public float[] Image { get; set; }
    }

    public class ModelOutput
    {
        [ColumnName("output")] // ONNX modelindeki çıktı ismiyle aynı olmalı
        public float[] Scores { get; set; }
    }

    public class MLModelEngine
    {
        private readonly MLContext _mlContext;
        private readonly ITransformer _model;
        private readonly PredictionEngine<ModelInput, ModelOutput> _predictionEngine;

        public MLModelEngine(string onnxModelPath)
        {
            _mlContext = new MLContext();

            // ML.NET Pipeline for ONNX
            var pipeline = _mlContext.Transforms.ApplyOnnxModel(
                outputColumnNames: new[] { "output" },
                inputColumnNames: new[] { "input" },
                modelFile: onnxModelPath);

            // Boş bir veri seti ile modeli "fit" ediyoruz (ONNX için sadece yükleme yapar)
            var emptyData = _mlContext.Data.LoadFromEnumerable(new List<ModelInput>());
            _model = pipeline.Fit(emptyData);

            _predictionEngine = _mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(_model);
        }

        public int Predict(float[] imageData)
        {
            var input = new ModelInput { Image = imageData };
            var result = _predictionEngine.Predict(input);

            // En yüksek skorlu indexi döndür (Argmax)
            return result.Scores
                .Select((score, index) => new { Score = score, Index = index })
                .OrderByDescending(x => x.Score)
                .First().Index;
        }
    }
}
