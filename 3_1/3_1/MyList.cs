namespace _3_1dars
{
    public class MyList : IMyList
    {
        private int[] _nums;
        private int arrIndex = 0;

        public int Capacity
        {
            get { return _nums.Length; }
        }

        public MyList(int capacity = 4)
        {
            _nums = new int[capacity];
        }

        public bool Add(int num)
        {
            if (arrIndex >= Capacity)
            {
                DoubleCapacity();
            }

            _nums[arrIndex] = num;
            arrIndex++;
            return true;
        }

        private void DoubleCapacity()
        {
            int[] newArr = new int[Capacity * 2];
            for (int i = 0; i < Capacity; i++)
            {
                newArr[i] = _nums[i];
            }
            _nums = newArr;
        }

        public bool Contains(int num)
        {
            return IndexOf(num) != -1;
        }

        public int GetById(int index)
        {
            if (index < 0 || index >= arrIndex)
                throw new IndexOutOfRangeException();

            return _nums[index];
        }

        public int IndexOf(int num)
        {
            for (int i = 0; i < arrIndex; i++)
            {
                if (_nums[i] == num)
                    return i;
            }
            return -1;
        }

        public bool Remove(int num)
        {
            for (int i = 0; i < arrIndex; i++)
            {
                if (_nums[i] == num)
                {
                    for (int j = i; j < arrIndex - 1; j++)
                    {
                        _nums[j] = _nums[j + 1];
                    }

                    arrIndex--;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveAll(int num)
        {
            bool removed = false;

            for (int i = 0; i < arrIndex; i++)
            {
                if (_nums[i] == num)
                {
                    for (int j = i; j < arrIndex - 1; j++)
                    {
                        _nums[j] = _nums[j + 1];
                    }

                    arrIndex--;
                    i--;
                    removed = true;
                }
            }
            return removed;
        }

        public bool RemoveAt(int index)
        {
            if (index < 0 || index >= arrIndex)
                return false;

            for (int i = index; i < arrIndex - 1; i++)
            {
                _nums[i] = _nums[i + 1];
            }

            arrIndex--;
            return true;
        }

        public void DisplayElements()
        {
            for (int i = 0; i < arrIndex; i++)
            {
                Console.Write(_nums[i] + " ");
            }
            Console.WriteLine();
        }
    }
}
