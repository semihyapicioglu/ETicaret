using System.Collections.Generic;
using ETicaret.Models.Entities;

namespace ETicaret.Models{
    public class IndexViewModel
    {
        public Address? Address {get;set;}
        public IEnumerable<Address>? Addresses { get; set; }
        public Band? Band {get;set;}
        public IEnumerable<Band>? Bands { get; set; }
        public Banner? Banner {get;set;}
        public IEnumerable<Banner>? Banners { get; set; }
        public Blog? Blog {get;set;}
        public IEnumerable<Blog>? Blogs { get; set; }
        public BlogCat? BlogCat {get;set;}
        public IEnumerable<BlogCat>? BlogCats { get; set; }
        public Site? Site {get;set;}
        public IEnumerable<Site>? Sites { get; set; }
        public Slide? Slide {get;set;}
        public IEnumerable<Slide>? Slides { get; set; }
    }
}