using System.Buffers.Text;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection.Metadata;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Priority_Queue
{
    internal class Program
    {
        public class InefficientPriorityQueue()
        {
            public string[] queue = new string[10];
            public int[] priority = new int[10];
            public int endOfQueue = 0;

            public void enqueue(string item,
                int priorityValue)
            {
                queue[endOfQueue] = item;
                priority[endOfQueue] = priorityValue;
                endOfQueue++;
            }

            public string dequeue()
            {
                if (endOfQueue == 0)
                    return null;

                int highestPriorityIndex = 0;
                for (int i = 1;
                     i < endOfQueue;
                     i++)
                {
                    if (priority[i] < priority[highestPriorityIndex])
                    {
                        highestPriorityIndex = i;
                    }
                }

                string result = queue[highestPriorityIndex];

                for (int i = highestPriorityIndex;
                     i < endOfQueue - 1;
                     i++)
                {
                    queue[i] = queue[i + 1];
                    priority[i] = priority[i + 1];
                }

                endOfQueue--;
                queue[endOfQueue] = null;
                priority[endOfQueue] = 0;

                return result;
            }
        }

        public class EfficientMaybeQueueBoolPriority()
        {
            public struct queueItem
            {
                public string name;
                public bool priority;
            }

            private queueItem[] items = new queueItem[10];
            private int priorityCount = 0;
            private int normalStart = 0;
            private int normalCount = 0;

            public void enQueue(queueItem item)
            {
                if (priorityCount + normalCount >= 10)
                    return;

                if (item.priority)
                {
                    for (int i = priorityCount + normalCount;
                         i > priorityCount;
                         i--)
                    {
                        items[i] = items[i - 1];
                    }

                    items[priorityCount] = item;
                    priorityCount++;
                    normalStart = priorityCount;
                }
                else
                {
                    items[priorityCount + normalCount] = item;
                    normalCount++;
                }
            }

            public string deQueue()
            {
                if (priorityCount + normalCount == 0)
                    return null;

                string result;

                if (priorityCount > 0)
                {
                    result = items[0].name;
                    for (int i = 0;
                         i < priorityCount + normalCount - 1;
                         i++)
                    {
                        items[i] = items[i + 1];
                    }

                    priorityCount--;
                    normalStart = priorityCount;
                    items[priorityCount + normalCount] = new queueItem();
                }
                else if (normalCount > 0)
                {
                    result = items[normalStart].name;
                    for (int i = normalStart;
                         i < priorityCount + normalCount - 1;
                         i++)
                    {
                        items[i] = items[i + 1];
                    }

                    normalCount--;
                    items[priorityCount + normalCount] = new queueItem();
                }
                else
                {
                    return null;
                }

                return result;
            }

            public bool IsEmpty() =>
                priorityCount + normalCount == 0;

            public int Count =>
                priorityCount + normalCount;
        }

        public class EfficientQueueIntPriority()
        {
            private List<(string text, int priority)> items = new();

            public void Add(string text,
                int priority)
            {
                items.Add((text, priority));
                MoveUp(items.Count - 1);
            }

            public string Remove()
            {
                if (items.Count == 0)
                    return null;

                string topItem = items[0].text;
                items[0] = items[^1];
                items.RemoveAt(items.Count - 1);
                if (items.Count > 0)
                    MoveDown(0);
                return topItem;
            }

            private void MoveUp(int i)
            {
                while (i > 0)
                {
                    int parent = (i - 1) / 2;
                    if (items[i].priority >= items[parent].priority)
                        break;
                    (items[i], items[parent]) = (items[parent], items[i]);
                    i = parent;
                }
            }

            private void MoveDown(int i)
            {
                while (true)
                {
                    int left = 2 * i + 1;
                    int right = 2 * i + 2;
                    int smallest = i;
                    if (left < items.Count && items[left].priority < items[smallest].priority)
                        smallest = left;
                    if (right < items.Count && items[right].priority < items[smallest].priority)
                        smallest = right;
                    if (smallest == i)
                        break;
                    (items[i], items[smallest]) = (items[smallest], items[i]);
                    i = smallest;
                }
            }
        }

        public class CircularQueue
        {
            private int frontPos = 0;
            private int backPos = 0;
            private string[] queue = new string[80];
            private int queueLength = 0;

            public void Enqueue(string item)
            {
                if (queueLength == queue.Length)
                {
                    throw new InvalidOperationException("Queue is full");
                }

                queue[backPos] = item;
                backPos = (backPos + 1) % queue.Length;
                queueLength++;
            }

            public string Dequeue()
            {
                if (queueLength == 0)
                {
                    throw new InvalidOperationException("Queue is empty");
                }

                string item = queue[frontPos];
                frontPos = (frontPos + 1) % queue.Length;
                queueLength--;
                return item;
            }
        }


        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}