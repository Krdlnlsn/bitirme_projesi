import onnx
import numpy as np
from onnx import numpy_helper

model = onnx.load('final_model.onnx')
print("First 30 initializers in ONNX model:")
for i, initializer in enumerate(model.graph.initializer):
    if i >= 30:
        break
    w = numpy_helper.to_array(initializer)
    print(f"  Name: {initializer.name}, Shape: {w.shape}, Min: {w.min():.6f}, Max: {w.max():.6f}, Mean: {w.mean():.6f}, Std: {w.std():.6f}")
