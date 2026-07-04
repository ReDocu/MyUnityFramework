using System;
using UnityEngine;

namespace Framework.ProcGen
{
    /// <summary>
    /// Serializable 2D array backed by a flat array (<c>index = x + y * width</c>), so grid
    /// patterns can be edited in the inspector and stored on ScriptableObjects. Lifted from
    /// unity-procedural-level-generation's <c>Array2DWrapper</c>; modernized by removing the
    /// public backing-array leak and the broken index/coordinate helpers.
    /// </summary>
    [Serializable]
    public class Array2DWrapper<T>
    {
        [SerializeField] private T[] array;
        [SerializeField, Delayed] private int width;
        [SerializeField, Delayed] private int height;

        public Array2DWrapper(int width, int height)
        {
            if (width < 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (height < 0) throw new ArgumentOutOfRangeException(nameof(height));
            this.width = width;
            this.height = height;
            array = new T[width * height];
        }

        public T this[int x, int y]
        {
            get => array[x + y * width];
            set => array[x + y * width] = value;
        }

        public int Width => width;
        public int Height => height;
        public int Length => array.Length;
    }
}
