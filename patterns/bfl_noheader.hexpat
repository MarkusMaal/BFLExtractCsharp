#include <std/mem>
#include <hex/core>

#pragma author MarkusMaal
#pragma description CMR/BFL files (no header)
#pragma endian little

// size of the entire file
u32 ContainerSize = std::mem::size();

// last 4 bytes
u32 TocPointer @ ContainerSize - 4; // points to start of file entries

struct FileEntry {
    u32 Size;
    u32 Offset;
    u32 StrLen;
    char Filename[StrLen];
    padding[while ($ % 4 != 0)]; // each entry must be aligned to 32-bit chunks
    u8 Filedata[Size] @ Offset;
    hex::core::add_virtual_file(Filename, Filedata);
} [[single_color]];

FileEntry Entries[while($ < ContainerSize - 4)] @ TocPointer;