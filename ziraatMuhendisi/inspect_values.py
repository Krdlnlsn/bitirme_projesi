import h5py
import numpy as np

with h5py.File('final_model.h5', 'r') as f:
    print("Checking H5 weights:")
    for layer in ['dense', 'dense_1']:
        if layer in f:
            print(f"\nLayer: {layer}")
            for weight_name in ['bias:0', 'kernel:0']:
                path = f"{layer}/{layer}/{weight_name}"
                if path in f:
                    w = np.array(f[path])
                    print(f"  {weight_name}: Shape={w.shape}, Min={w.min():.6f}, Max={w.max():.6f}, Mean={w.mean():.6f}, Std={w.std():.6f}")

    print("\nChecking some EfficientNetB0 weights:")
    # Let's find some conv layer weights in efficientnetb0
    count = 0
    def find_conv(name, obj):
        global count
        if isinstance(obj, h5py.Dataset) and 'kernel:0' in name and count < 3:
            w = np.array(obj)
            print(f"  Dataset: {name}")
            print(f"    Shape={w.shape}, Min={w.min():.6f}, Max={w.max():.6f}, Mean={w.mean():.6f}, Std={w.std():.6f}")
            count += 1
            
    f.visititems(find_conv)
