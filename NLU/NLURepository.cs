using Microsoft.ML;
using Microsoft.ML.Data;
using Models;
using System.Text.RegularExpressions;

namespace NLU
{
    public class NLURepository : INLURepository
    {
        private readonly MLContext _mlContext;
        private readonly ITransformer _trainedModel;
        private readonly PredictionEngine<NLUData, NLUDataIntentPrediction> _predictor;

        private readonly IDataView _unsupervisedData;
        private readonly ITransformer _kmeansModel;
        private readonly Dictionary<uint, string> _clusterToIntent;
        public NLURepository()
        {

            _mlContext = new MLContext();

            // Supervised pipeline
            //Brug korrekt absolut sti
            var path = "C:\\Users\\LilleBRG\\source\\repos\\MachineLearningValgfag2025\\ChatBot\\Data\\vet_intents.csv";
            //var path = Path.Combine(AppContext.BaseDirectory, "Data", "hotel_intents.csv");

            // Fejlbesked hvis fil ikke findes
            if (!File.Exists(path))
                throw new FileNotFoundException($"CSV-filen blev ikke fundet: {path}");

            // Load supervised træningsdata
            var data = _mlContext.Data.LoadFromTextFile<NLUData>(
                path: path,
                hasHeader: true,
                separatorChar: ',');

            var pipeline = _mlContext.Transforms.Text.FeaturizeText("Features", nameof(NLUData.Text))
                .Append(_mlContext.Transforms.Conversion.MapValueToKey("Label", nameof(NLUData.Intent)))
                .Append(_mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy("Label", "Features"))
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            _trainedModel = pipeline.Fit(data);
            _predictor = _mlContext.Model.CreatePredictionEngine<NLUData, NLUDataIntentPrediction>(_trainedModel);

            // Unsupervised KMeans fallback
            _unsupervisedData = _mlContext.Data.LoadFromTextFile<NLUData>(
         path: path, hasHeader: true, separatorChar: ',');
            var kmeansPipeline = _mlContext.Transforms.Text.FeaturizeText("Features", nameof(NLUData.Text))
                .Append(_mlContext.Clustering.Trainers.KMeans("Features", numberOfClusters: 3));

            _kmeansModel = kmeansPipeline.Fit(_unsupervisedData);

            // Map cluster IDs to intent heuristically (for fallback explanation)
            _clusterToIntent = new Dictionary<uint, string>
        {
            { 0, "Physical" },
            { 1, "Mental" },
            };
        }

        public NLUResult Predict(string input)
        {
            var prediction = _predictor.Predict(new NLUData { Text = input });

            if (!string.IsNullOrEmpty(prediction.PredictedIntent))
            {
                var entities = ExtractEntities(input);
                if (entities != null)
                    return new NLUResult(prediction.PredictedIntent, entities);
                else
                    return new NLUResult("GetAnimal", null);
            }

            // Fallback for clustering
            var vectorized = _mlContext.Data.LoadFromEnumerable(new[]
            {
            new NLUData { Text = input }
            });

            var transformed = _kmeansModel.Transform(vectorized);
            var clusterColumn = transformed.GetColumn<uint>("PredictedLabel").FirstOrDefault();
            var fallbackIntent = _clusterToIntent.GetValueOrDefault(clusterColumn, "Unknown");

            return new NLUResult(fallbackIntent, ExtractEntities(input));
        }

        private Dictionary<string, string> ExtractEntities(string input)
        {
            var entities = new Dictionary<string, string>();

            input = input.ToLower();

            // Age: matches "10 year old", "10 years old", "20 yo"
            var ageMatch = Regex.Match(input, @"(\d+)\s*(?:years?\s*old|yo)", RegexOptions.IgnoreCase);
            if (ageMatch.Success)
                entities["Age"] = ageMatch.Groups[1].Value;

            // Breed: look for "is a/an <breed>", "breed is <breed>", or "dog is a <breed>"
            var breedMatch = Regex.Match(input, @"(?:breed\s+is|is\s+a|is\s+an|dog\s+is\s+a|dog\s+is\s+an)\s+([a-zæøå\s]+)", RegexOptions.IgnoreCase);
            if (breedMatch.Success)
                entities["Breed"] = breedMatch.Groups[1].Value.Trim();

            return entities.Count > 1 ? entities : null;
        }

    }
}
