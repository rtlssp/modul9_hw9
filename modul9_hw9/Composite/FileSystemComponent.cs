namespace modul9_hw9.Composite;

using System;
using System.Collections.Generic;

public abstract class FileSystemComponent
{
    private string name;

    public string Name => name; 

    public FileSystemComponent(string name)
    {
        this.name = name;
    }

    public abstract void Display(int indent = 0);
    public abstract int GetSize();
}

