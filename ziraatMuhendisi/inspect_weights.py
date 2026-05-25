import h5py

with h5py.File('final_model.h5', 'r') as f:
    for key in ['dense', 'dense_1', 'dropout', 'dropout_1']:
        if key in f:
            print(f"\nKey: {key}")
            grp = f[key]
            for k in grp.keys():
                print(f"  Subkey: {k}")
                if hasattr(grp[k], 'keys'):
                    for sk in grp[k].keys():
                        print(f"    Sub-subkey: {sk}")
                        val = grp[k][sk]
                        if hasattr(val, 'shape'):
                            print(f"      Shape: {val.shape}")
                elif hasattr(grp[k], 'shape'):
                    print(f"    Shape: {grp[k].shape}")
