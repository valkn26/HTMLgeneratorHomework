using System;
using System.Data;
using System.IO;

namespace FileWrite
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How many blogs?: ");
            int numBlogs = Convert.ToInt32(Console.ReadLine());

            DataTable table = new DataTable("Blogs");
            table.Columns.Add("Title", typeof(string));
            table.Columns.Add("Content", typeof(string));
            
            using (StreamWriter sw = new StreamWriter("Blogs.html"))
            {
                for (int i = 1; i <= numBlogs; i++)
                {
                    Console.Write($"Enter title of blog {i}: ");
                    string postTitle = Console.ReadLine();

                    Console.Write($"Enter content of blog {i}: ");
                    string postContent = Console.ReadLine();

                    DataRow row = table.NewRow();
                    row["Title"] = postTitle;
                    row["Content"] = postContent;
                    table.Rows.Add(row);
                    
                    sw.WriteLine($"<h2>{postTitle}</h2>");
                    sw.WriteLine($"<p>{postContent}</p>");
                }
                Console.WriteLine("Completed input");
                sw.Close();
            }
        }
    }
}

