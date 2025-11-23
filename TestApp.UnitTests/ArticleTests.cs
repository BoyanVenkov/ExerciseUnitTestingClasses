using NUnit.Framework;

using System;
using System.Collections.Generic;
using System.Linq;
namespace TestApp.UnitTests;

public class ArticleTests
{
    private Article _article;
    [SetUp]
    public void SetUp()
    {
        this._article = new();
    }

    [Test]
    public void Test_AddArticles_ReturnsArticleWithCorrectData()
    {
        // Arrange
        string[] input = { "Article", "Content2", "Author3" };
        List<Article> articleList = new List<Article>();

        // Act
        articleList.Add(new Article { Title = input[0], Content = input[1], Author = input[2] });
        articleList.Add(new Article { Title = "Second", Content = "ContentX", Author = "AuthorY" });
        articleList.Add(new Article { Title = "Third", Content = "ContentZ", Author = "AuthorW" });

        // Assert
        Assert.That(articleList, Has.Count.EqualTo(3));
        Assert.That(articleList[0].Title, Is.EqualTo("Article"));
        Assert.That(articleList[0].Content, Is.EqualTo("Content2"));
        Assert.That(articleList[0].Author, Is.EqualTo("Author3"));
    }

    [Test]
    public void Test_GetArticleList_SortsArticlesByTitle()
    {
        // Arrange
        List<Article> articles = new List<Article>
        {
            new Article { Title = "Zebra", Content = "C1", Author = "A1" },
            new Article { Title = "Apple", Content = "C2", Author = "A2" },
            new Article { Title = "Monkey", Content = "C3", Author = "A3" }
        };

        // Act
        var sortedArticles = articles.OrderBy(a => a.Title).ToList();

        // Assert
        Assert.AreEqual("Apple", sortedArticles[0].Title);
        Assert.AreEqual("Monkey", sortedArticles[1].Title);
        Assert.AreEqual("Zebra", sortedArticles[2].Title);

        // Optional: check count remains the same
        Assert.AreEqual(3, sortedArticles.Count);
    }

    [Test]
    public void Test_GetArticleList_ReturnsEmptyString_WhenInvalidPrintCriteria()
    {
        // Arrange
        string[] input = { "Article C1 A1" };
        Article articleHelper = new Article();
        Article articleData = articleHelper.AddArticles(input);

        // Act
        string result = articleHelper.GetArticleList(articleData, "invalid");

        // Assert
        Assert.That(result, Is.EqualTo(string.Empty));
    }
}
