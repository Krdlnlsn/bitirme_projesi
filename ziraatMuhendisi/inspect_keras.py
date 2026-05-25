import tensorflow as tf

try:
    model = tf.keras.models.load_model('final_model.h5')
    print("SUCCESS: Loaded model directly.")
    model.summary()
except Exception as e:
    print("ERROR loading model directly:", e)
