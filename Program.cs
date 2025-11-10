// Given the head of a singly linked list, return true if it is a palindrome or false otherwise.
class Program
{
    static void Main(string[] args)
    {
        // Build the linked list: 1 -> 2 -> 2 -> 1
        ListNode head = new ListNode(1,
            new ListNode(2,
                new ListNode(2,
                    new ListNode(1))));

        Solution solution = new Solution();
        bool result = solution.IsPalindrome(head);

        Console.WriteLine("Is Palindrome? " + result);
    }
}


public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}

public class Solution
{
    public bool IsPalindrome(ListNode head)
    {
        if (head == null || head.next == null)
            return true;

        // Step 1: Find the middle of the list
        ListNode slow = head;
        ListNode fast = head;

        while (fast != null && fast.next != null)
        {
            slow = slow.next;
            fast = fast.next.next;
        }

        // Step 2: Reverse the second half
        ListNode secondHalf = Reverse(slow);
        ListNode firstHalf = head;

        // Step 3: Compare both halves
        while (secondHalf != null)
        {
            if (firstHalf.val != secondHalf.val)
                return false;

            firstHalf = firstHalf.next;
            secondHalf = secondHalf.next;
        }

        return true;
    }

    private ListNode Reverse(ListNode head)
    {
        ListNode prev = null;
        while (head != null)
        {
            ListNode nextNode = head.next;
            head.next = prev;
            prev = head;
            head = nextNode;
        }
        return prev;
    }
}