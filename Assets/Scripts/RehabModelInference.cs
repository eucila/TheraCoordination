using System.Collections.Generic;
using Unity.InferenceEngine;
using UnityEngine;

public class RehabModelInference : MonoBehaviour
{
    [Header("Modelo ONNX")]
    public ModelAsset modelAsset;

    private Model runtimeModel;
    private Worker worker;
    private const int INPUT_SIZE = 240;

    void Start()
    {
        if (modelAsset == null)
        {
            Debug.LogError("Modelo ONNX não atribuído!");
            return;
        }

        runtimeModel = ModelLoader.Load(modelAsset);
        worker = new Worker(runtimeModel, BackendType.GPUCompute);

        Debug.Log("Modelo de Reabilitação carregado com sucesso.");
    }

    public bool EvaluateMovement(float[] kinematicData)
    {
        if (kinematicData.Length != INPUT_SIZE)
        {
            Debug.LogError($"Tamanho de entrada incorreto. Esperado {INPUT_SIZE}, recebido {kinematicData.Length}");
            return false;
        }

        using Tensor<float> inputTensor = new Tensor<float>(new TensorShape(1, INPUT_SIZE), kinematicData);

        // Schedule the inference
        worker.Schedule(inputTensor);

        // Get reference to output tensor
        Tensor<float> outputTensor = worker.PeekOutput() as Tensor<float>;

        if (outputTensor != null)
        {
            // Download to CPU - this blocks until inference is complete[citation:5]
            float[] results = outputTensor.DownloadToArray();
            float prediction = results[0];
            return prediction > 0.5f;
        }

        // Fallback for int output
        Tensor<int> intOutput = worker.PeekOutput() as Tensor<int>;
        if (intOutput != null)
        {
            int[] results = intOutput.DownloadToArray();
            return results[0] == 1;
        }

        Debug.LogError("Erro ao obter output do modelo!");
        return false;
    }

    void OnDestroy()
    {
        worker?.Dispose();
    }
}