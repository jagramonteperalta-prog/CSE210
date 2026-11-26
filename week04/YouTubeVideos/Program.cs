using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video("My Conversion Story", "John", 300);

        Comment comment1 = new Comment("John", "This was really helpful!");
        Comment comment2 = new Comment("Maria", "I learned a lot from this!");
        Comment comment3 = new Comment("David", "Great video!");
        Comment comment4 = new Comment("Sarah", "Thanks for sharing this!");

        video1.AddComment(comment1);
        video1.AddComment(comment2);
        video1.AddComment(comment3);
        video1.AddComment(comment4);

        Video video2 = new Video("My Service as a Missionary for the Church of Jesus Christ of Latter Day Saints", "John", 450);

        Comment comment5 = new Comment("Carlos", "This video was really interesting");
        Comment comment6 = new Comment("Emma", "I really enjoyed watching this.");
        Comment comment7 = new Comment("Daniel", "You explained everything very clearly.");
        Comment comment8 = new Comment("Samira", "Great video! I learned something new.");

        video2.AddComment(comment5);
        video2.AddComment(comment6);
        video2.AddComment(comment7);
        video2.AddComment(comment8);

        Video video3 = new Video("Enduring to The End", "John", 500);

        Comment comment9 = new Comment("Alex", "Thank you for sharing your testimony");
        Comment comment10 = new Comment("Olivia", "I definitely needed this. Thank you!");
        Comment comment11 = new Comment("Michael", "The examples made this much easier to understand.");
        Comment comment12 = new Comment("Isabella", "Looking forward to your next video!");

        video3.AddComment(comment9);
        video3.AddComment(comment10);
        video3.AddComment(comment11);
        video3.AddComment(comment12);

        List<Video> videos = new List<Video>();

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);

        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video.GetTitle()}");
            Console.WriteLine($"Author: {video.GetAuthor()}");
            Console.WriteLine($"Video Length: {video.GetVideoLength()}");
            Console.WriteLine($"Comment Count: {video.GetCommentCount()}");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"Commenter: {comment.GetCommenterName()}");
                Console.WriteLine($"Comment: {comment.GetCommentText()}");
            }

            Console.WriteLine();
        }
    }
}