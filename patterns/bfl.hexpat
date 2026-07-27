#include <hex/core>

#pragma author MarkusMaal
#pragma description CMR2/BFL files (decompressed)
#pragma magic [ 43 4D 50 52 ] @ 0x00
#pragma endian little

// header
char Magic[4] @ 0;
u32 ContainerSize @ 4; // excluding header

// last 4 bytes
u32 TocPointer @ ContainerSize + 4; // points to start of file entries

struct FileEntry {
    u32 Size;
    u32 Offset; // absolute offset = Offset + 8
    u32 StrLen;
    char Filename[StrLen];
    padding[while ($ % 4 != 0)]; // each entry must be aligned to 32-bit chunks
    u8 Filedata[Size] @ Offset + 8;
    hex::core::add_virtual_file(Filename, Filedata);
} [[single_color]];

FileEntry Entries[while($ < ContainerSize + 4)] @ TocPointer + 0x8;