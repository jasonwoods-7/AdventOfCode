namespace AoC.Extensions;

public static class LinkedListNodeExtensions
{
    extension<T>(LinkedListNode<T> node)
    {
        public LinkedListNode<T> NextOrFirst() => node.Next ?? node.List!.First!;

        public LinkedListNode<T> PreviousOrLast() => node.Previous ?? node.List!.Last!;
    }
}
