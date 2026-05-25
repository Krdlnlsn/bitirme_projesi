import h5py
import onnx
from onnx import numpy_helper
import numpy as np

with h5py.File('final_model.h5', 'r') as f:
    # Let's find stem_conv weights in H5
    path = "efficientnetb0/stem_conv/kernel:0"
    if path in f:
        w_h5 = np.array(f[path])
        print("H5 stem_conv/kernel:0:")
        print(f"  Shape={w_h5.shape}, Min={w_h5.min():.6f}, Max={w_h5.max():.6f}, Mean={w_h5.mean():.6f}, Std={w_h5.std():.6f}")

model = onnx.load('final_model.onnx')
for initializer in model.graph.initializer:
    if 'stem_conv' in initializer.name and 'weight' in initializer.name:
        w_onnx = numpy_helper.to_array(initializer)
        print("ONNX stem_conv weights:")
        print(f"  Shape={w_onnx.shape}, Min={w_onnx.min():.6f}, Max={w_onnx.max():.6f}, Mean={w_onnx.mean():.6f}, Std={w_onnx.std():.6f}")
