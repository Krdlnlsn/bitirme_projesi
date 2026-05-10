// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'bitki_analizi.dart';

// **************************************************************************
// TypeAdapterGenerator
// **************************************************************************

class BitkiAnaliziAdapter extends TypeAdapter<BitkiAnalizi> {
  @override
  final int typeId = 0;

  @override
  BitkiAnalizi read(BinaryReader reader) {
    final numOfFields = reader.readByte();
    final fields = <int, dynamic>{
      for (int i = 0; i < numOfFields; i++) reader.readByte(): reader.read(),
    };
    return BitkiAnalizi()
      ..imagePath = fields[0] as String
      ..hastalik = fields[1] as String
      ..guvenOrani = fields[2] as double
      ..tarih = fields[3] as DateTime
      ..mesajlar = (fields[4] as List?)?.cast<dynamic>();
  }

  @override
  void write(BinaryWriter writer, BitkiAnalizi obj) {
    writer
      ..writeByte(5)
      ..writeByte(0)
      ..write(obj.imagePath)
      ..writeByte(1)
      ..write(obj.hastalik)
      ..writeByte(2)
      ..write(obj.guvenOrani)
      ..writeByte(3)
      ..write(obj.tarih)
      ..writeByte(4)
      ..write(obj.mesajlar);
  }

  @override
  int get hashCode => typeId.hashCode;

  @override
  bool operator ==(Object other) =>
      identical(this, other) ||
          other is BitkiAnaliziAdapter &&
              runtimeType == other.runtimeType &&
              typeId == other.typeId;
}