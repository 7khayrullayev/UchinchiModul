namespace _3_1dars
{
    public interface IMyList
    {
        bool Add(int num);
        bool RemoveAll(int num);
        bool Remove(int num);
        bool Contains(int num);
        int IndexOf(int num);
        bool RemoveAt(int index);
        int GetById(int index);
        void DisplayElements();
    }
}
