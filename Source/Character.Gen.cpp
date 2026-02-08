// This code was auto-generated. Do not modify it.

#include "Engine/Scripting/BinaryModule.h"
#include "Character.Gen.h"

StaticallyLinkedBinaryModuleInitializer StaticallyLinkedBinaryModuleCharacter(GetBinaryModuleCharacter);

extern "C" BinaryModule* GetBinaryModuleCharacter()
{
    static NativeBinaryModule module("Character");
    return &module;
}
