import h5py

with h5py.File('final_model.h5', 'r') as f:
    for key in f.keys():
        print("Top-level key:", key)
        if hasattr(f[key], 'keys'):
            for subkey in f[key].keys():
                print("  Sub-key:", subkey)
                if hasattr(f[key][subkey], 'keys'):
                    for subkey2 in f[key][subkey].keys():
                        print("    Sub-key 2:", subkey2)
