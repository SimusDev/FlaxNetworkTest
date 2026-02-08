// This code was auto-generated. Do not modify it.

#include "Engine/Scripting/BinaryModule.h"
#include "Resources.Gen.h"

StaticallyLinkedBinaryModuleInitializer StaticallyLinkedBinaryModuleResources(GetBinaryModuleResources);

extern "C" BinaryModule* GetBinaryModuleResources()
{
    static NativeBinaryModule module("Resources");
    return &module;
}
