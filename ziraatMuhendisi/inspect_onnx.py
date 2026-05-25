import onnxruntime as ort
import numpy as np

try:
    session = ort.InferenceSession('final_model.onnx')
    print("Inputs:")
    for input_meta in session.get_inputs():
        print(f"  Name: {input_meta.name}, Shape: {input_meta.shape}, Type: {input_meta.type}")
    print("Outputs:")
    for output_meta in session.get_outputs():
        print(f"  Name: {output_meta.name}, Shape: {output_meta.shape}, Type: {output_meta.type}")
except Exception as e:
    print("Error:", e)
