// This code was auto-generated. Do not modify it.

#include "Engine/Scripting/BinaryModule.h"
#include "Entity.Gen.h"

StaticallyLinkedBinaryModuleInitializer StaticallyLinkedBinaryModuleEntity(GetBinaryModuleEntity);

extern "C" BinaryModule* GetBinaryModuleEntity()
{
    static NativeBinaryModule module("Entity");
    return &module;
}
