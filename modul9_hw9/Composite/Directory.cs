namespace modul9_hw9.Composite;

using System;
using System.Collections.Generic;

public class Directory : FileSystemComponent
    {
        private List<FileSystemComponent> children = new List<FileSystemComponent>();

        public Directory(string name) : base(name) { }
        public void Add(FileSystemComponent component)
        {
            if (!children.Contains(component))
            {
                children.Add(component);
            }
            else
            {
                Console.WriteLine($"Компонент '{component.Name}' уже существует в папке '{Name}'.");
            }
        }
        
        public void Remove(FileSystemComponent component)
        {
            if (children.Contains(component))
            {
                children.Remove(component);
            }
            else
            {
                Console.WriteLine($"Компонент '{component.Name}' не найден в папке '{Name}'.");
            }
        }

        public override void Display(int indent = 0)
        {
            Console.WriteLine(new string(' ', indent) + $"+ {Name} (Папка)");
            foreach (var child in children)
            {
                child.Display(indent + 4);
            }
        }

        public override int GetSize()
        {
            int totalSize = 0;
            foreach (var child in children)
            {
                totalSize += child.GetSize();
            }
            return totalSize;
        }
    }

