namespace CodePulse.API.Models.BlogPost
{
    public class BlogPost
    {
        public int Id { get; set; }

        public string stTitle { get; set; }

        public string stShortDescription { get; set; }

        public string stContent { get; set; }

        public string stFeaturedImageUrl { get; set; }

        public DateTime dtDateCreated { get; set; }

        public string stAuthor { get; set; }

        public bool IsVisible {  get; set; }
    }
}
