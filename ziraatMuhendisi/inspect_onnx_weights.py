import onnx
import numpy as np
from onnx import numpy_helper

try:
    model = onnx.load('final_model.onnx')
    print("ONNX Model loaded successfully.")
    
    # List first 10 initializers and their shapes/ranges
    print("\nInitializers in ONNX model:")
    count = 0
    for initializer in model.graph.initializer:
        w = numpy_helper.to_array(initializer)
        # If it's a weights parameter (e.g. kernel or bias of dense_1)
        if 'dense' in initializer.name or count < 5:
            print(f"  Name: {initializer.name}, Shape: {w.shape}, Min: {w.min():.6f}, Max: {w.max():.6f}, Mean: {w.mean():.6f}, Std: {w.std():.6f}")
            count += 1
except Exception as e:
    print("Error:", e)
