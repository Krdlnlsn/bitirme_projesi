import h5py

def print_structure(name, obj):
    if isinstance(obj, h5py.Dataset):
        print(f"Dataset: {name}, Shape: {obj.shape}")

with h5py.File('final_model.h5', 'r') as f:
    f.visititems(print_structure)
