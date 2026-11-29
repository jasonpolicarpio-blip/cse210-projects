using System;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video("How to solve a Rubik's Cube", "John Smith", 300);
        video1.AddComment(new Comment("Alice", "Great tutorial!"));
        video1.AddComment(new Comment("Bob", "Thanks for the tips!"));
        video1.AddComment(new Comment("Charlie", "I finally solved it!"));

        Video video2 = new Video("How to cook pasta", "Jane Doe", 600);
        video2.AddComment(new Comment("David", "This recipe is amazing!"));
        video2.AddComment(new Comment("Eve", "I love pasta!"));
        video2.AddComment(new Comment("Frank", "Great recipe, thanks!"));

        Video video3 = new Video("How to play guitar", "Mike Johnson", 900);
        video3.AddComment(new Comment("Grace", "I've been learning guitar for years, and this helped a lot!"));
        video3.AddComment(new Comment("Hannah", "I can't wait to try this!"));
        video3.AddComment(new Comment("Ian", "This is a great tutorial, thanks!"));

        List<Video> videos = new List<Video>
        {
            video1,
            video2,
            video3
        };

        foreach (Video video in videos)
        {
            video.DisplayVideoInfo();
            Console.WriteLine();
        }
    }
}