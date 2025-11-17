namespace modul9_hw9.Composite;

using System;
public class File : FileSystemComponent
    {
        private int size; 

        public File(string name, int size) : base(name)
        {
            this.size = size;
        }

        public override void Display(int indent = 0)
        {
            Console.WriteLine(new string(' ', indent) + $"- {Name} (Файл, {size} KB)");
        }

        public override int GetSize()
        {
            return size; 
        }
}


