using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DataAugmentor
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputPath = @"c:\Users\casper\Desktop\chatbot\PlantPlusChatbot.Api\Data\training_data.csv";
            string outputPath = @"c:\Users\casper\Desktop\chatbot\PlantPlusChatbot.Api\Data\training_data_augmented.csv";

            if (!File.Exists(inputPath))
            {
                Console.WriteLine("Input file not found.");
                return;
            }

            var lines = File.ReadAllLines(inputPath).ToList();
            var header = lines[0];
            var data = lines.Skip(1).Select(l => l.Split(',')).ToList();

            var augmentedData = new List<string[]>();
            var prefixes = new[] { "hocam", "usta", "selam", "merhaba", "kardeşim", "yardım et", "lütfen", "acil", "söyler misin", "bakabilir misin" };
            var suffixes = new[] { "lütfen", "acil", "ne dersin", "hocam", "usta", "ya", "sence?", "yardım", "bekliyorum" };

            var random = new Random(42);

            foreach (var row in data)
            {
                if (row.Length < 2) continue;
                string text = row[0].Trim('"');
                string label = row[1];

                // Add original
                augmentedData.Add(new[] { $"\"{text}\"", label });

                // Augmentation 1: Add Prefix
                if (random.NextDouble() > 0.5)
                {
                    string p = prefixes[random.Next(prefixes.Length)];
                    augmentedData.Add(new[] { $"\"{p} {text}\"", label });
                }

                // Augmentation 2: Add Suffix
                if (random.NextDouble() > 0.5)
                {
                    string s = suffixes[random.Next(suffixes.Length)];
                    augmentedData.Add(new[] { $"\"{text} {s}\"", label });
                }

                // Augmentation 3: Prefix + Suffix
                if (random.NextDouble() > 0.7)
                {
                    string p = prefixes[random.Next(prefixes.Length)];
                    string s = suffixes[random.Next(suffixes.Length)];
                    augmentedData.Add(new[] { $"\"{p} {text} {s}\"", label });
                }
                
                // Augmentation 4: Simple Typos (Simulated)
                if (random.NextDouble() > 0.8 && text.Length > 5)
                {
                    string typo = text.Replace("lar", "lr").Replace("ler", "lr").Replace("mi", "m").Replace("nasıl", "nası");
                    augmentedData.Add(new[] { $"\"{typo}\"", label });
                }
            }

            // Write results
            using (var sw = new StreamWriter(outputPath))
            {
                sw.WriteLine(header);
                foreach (var row in augmentedData.Distinct(new ArrayComparer()))
                {
                    sw.WriteLine($"{row[0]},{row[1]}");
                }
            }

            Console.WriteLine($"Original: {data.Count} rows");
            Console.WriteLine($"Augmented: {augmentedData.Distinct(new ArrayComparer()).Count()} rows");
            Console.WriteLine($"Saved to: {outputPath}");
        }

        class ArrayComparer : IEqualityComparer<string[]>
        {
            public bool Equals(string[] x, string[] y) => x[0] == y[0] && x[1] == y[1];
            public int GetHashCode(string[] obj) => HashCode.Combine(obj[0], obj[1]);
        }
    }
}
