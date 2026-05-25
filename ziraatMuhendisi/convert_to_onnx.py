import os
import tensorflow as tf
from tensorflow.keras.applications import EfficientNetB0
from tensorflow.keras.layers import Dense, GlobalAveragePooling2D, Dropout
from tensorflow.keras.models import Model
import tf2onnx
import onnx

# Reconstruct the model architecture
def build_model():
    base_model = EfficientNetB0(weights=None, include_top=False, input_shape=(224, 224, 3))
    x = base_model.output
    x = GlobalAveragePooling2D()(x)
    x = Dense(512, activation='relu', name='dense')(x)
    # Dropout usually doesn't have weights, so its absence in H5 keys is normal
    predictions = Dense(35, activation='softmax', name='dense_1')(x)
    
    model = Model(inputs=base_model.input, outputs=predictions)
    return model

model_path = "final_model.h5"
output_path = "final_model.onnx"

print(f"Building model architecture...")
model = build_model()

print(f"Loading weights from: {model_path}")
try:
    model.load_weights(model_path)
    print("Weights loaded successfully.")
except Exception as e:
    print(f"Weight loading failed: {e}")
    # Try loading by name if shapes match
    model.load_weights(model_path, by_name=True)
    print("Weights loaded by name.")

# 2. ONNX formatına çevir
spec = (tf.TensorSpec((None, 224, 224, 3), tf.float32, name="input"),)

model_proto, _ = tf2onnx.convert.from_keras(model, input_signature=spec, opset=13)
onnx.save(model_proto, output_path)

print(f"Model başarıyla çevrildi: {output_path}")
