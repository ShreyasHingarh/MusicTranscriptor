using ModelClasses;

namespace ModelTrainer.Training;

public static class ModelTrainingExtensions
{
    public static ModelGradients CreateGradients(this LstmOnsetsFramesModel model) => new(model);

    public static void Apply(
        this LstmOnsetsFramesModel model,
        ModelGradients gradients,
        AdamState optimizer,
        double learningRate,
        double clip,
        double weightDecay)
    {
        optimizer.Step++;
        optimizer.Update(model.InputWeights, gradients.InputWeights, learningRate, clip, weightDecay);
        optimizer.Update(model.RecurrentWeights, gradients.RecurrentWeights, learningRate, clip, weightDecay);
        optimizer.Update(model.LstmBiases, gradients.LstmBiases, learningRate, clip, 0.0);
        optimizer.Update(model.FrameOutputWeights, gradients.FrameOutputWeights, learningRate, clip, weightDecay);
        optimizer.Update(model.FrameOutputBias, gradients.FrameOutputBias, learningRate, clip, 0.0);
        optimizer.Update(model.OnsetOutputWeights, gradients.OnsetOutputWeights, learningRate, clip, weightDecay);
        optimizer.Update(model.OnsetOutputBias, gradients.OnsetOutputBias, learningRate, clip, 0.0);
        optimizer.Update(model.FrameOnsetWeight, gradients.FrameOnsetWeight, learningRate, clip, weightDecay);
        optimizer.Update(model.FrameTemplateWeight, gradients.FrameTemplateWeight, learningRate, clip, weightDecay);
        optimizer.Update(model.OnsetTemplateDeltaWeight, gradients.OnsetTemplateDeltaWeight, learningRate, clip, weightDecay);
    }
}

public sealed class ModelGradients
{
    public double[] InputWeights { get; }
    public double[] RecurrentWeights { get; }
    public double[] LstmBiases { get; }
    public double[] FrameOutputWeights { get; }
    public double[] FrameOutputBias { get; }
    public double[] OnsetOutputWeights { get; }
    public double[] OnsetOutputBias { get; }
    public double[] FrameOnsetWeight { get; }
    public double[] FrameTemplateWeight { get; }
    public double[] OnsetTemplateDeltaWeight { get; }

    public ModelGradients(LstmOnsetsFramesModel model)
    {
        InputWeights = new double[model.InputWeights.Length];
        RecurrentWeights = new double[model.RecurrentWeights.Length];
        LstmBiases = new double[model.LstmBiases.Length];
        FrameOutputWeights = new double[model.FrameOutputWeights.Length];
        FrameOutputBias = new double[1];
        OnsetOutputWeights = new double[model.OnsetOutputWeights.Length];
        OnsetOutputBias = new double[1];
        FrameOnsetWeight = new double[1];
        FrameTemplateWeight = new double[1];
        OnsetTemplateDeltaWeight = new double[1];
    }
}

public sealed class AdamState
{
    private readonly Dictionary<double[], (double[] M, double[] V)> _state = new(ReferenceEqualityComparer.Instance);
    public int Step { get; set; }
    public double Beta1 { get; set; } = 0.9;
    public double Beta2 { get; set; } = 0.999;
    public double Epsilon { get; set; } = 1e-8;

    public void Update(double[] parameter, double[] gradient, double learningRate, double clip, double weightDecay)
    {
        if (!_state.TryGetValue(parameter, out var slot))
        {
            slot = (new double[parameter.Length], new double[parameter.Length]);
            _state[parameter] = slot;
        }

        var bias1 = 1.0 - Math.Pow(Beta1, Step);
        var bias2 = 1.0 - Math.Pow(Beta2, Step);
        for (var i = 0; i < parameter.Length; i++)
        {
            var value = gradient[i] + weightDecay * parameter[i];
            var clipped = Math.Clamp(value, -clip, clip);
            slot.M[i] = Beta1 * slot.M[i] + (1.0 - Beta1) * clipped;
            slot.V[i] = Beta2 * slot.V[i] + (1.0 - Beta2) * clipped * clipped;
            var mean = slot.M[i] / bias1;
            var variance = slot.V[i] / bias2;
            parameter[i] -= learningRate * mean / (Math.Sqrt(variance) + Epsilon);
        }
    }
}
