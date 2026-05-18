using System.ComponentModel.DataAnnotations;

namespace TestWebApp.Models
{
    public class FounderProfile
    {
        public int Id { get; set; }

        // ── Page header ──────────────────────────────────────────
        [MaxLength(200)]
        public string PageTitle { get; set; } = "Meet Our Founder";

        [MaxLength(300)]
        public string PageSubtitle { get; set; } = "Visionary leadership driving motivational excellence";

        // ── Photo ────────────────────────────────────────────────
        [MaxLength(500)]
        public string? PhotoPath { get; set; }

        // ── Bio ──────────────────────────────────────────────────
        [MaxLength(200)]
        public string BioHeading { get; set; } = "Inspiring Change Through Education";

        [MaxLength(1000)]
        public string BioLeadText { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string BioParagraph1 { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? BioParagraph2 { get; set; }

        [MaxLength(2000)]
        public string? BioParagraph3 { get; set; }

        // ── Stats ────────────────────────────────────────────────
        [MaxLength(100)]
        public string Stat1Value { get; set; } = "35+ Years";

        [MaxLength(200)]
        public string Stat1Label { get; set; } = "of spiritual motivation & excellence";

        [MaxLength(100)]
        public string Stat2Value { get; set; } = "1,00,000+";

        [MaxLength(200)]
        public string Stat2Label { get; set; } = "Lives Transformed";

        [MaxLength(100)]
        public string Stat3Value { get; set; } = "15+";

        [MaxLength(200)]
        public string Stat3Label { get; set; } = "Educational awards and recognitions";

        // ── Philosophy / Quote ───────────────────────────────────
        [MaxLength(2000)]
        public string Quote { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Belief1Title { get; set; } = "Personalized Learning";

        [MaxLength(300)]
        public string Belief1Text { get; set; } = "Every student learns differently";

        [MaxLength(100)]
        public string Belief2Title { get; set; } = "Community Support";

        [MaxLength(300)]
        public string Belief2Text { get; set; } = "Learning is enhanced through connection";

        [MaxLength(100)]
        public string Belief3Title { get; set; } = "Continuous Growth";

        [MaxLength(300)]
        public string Belief3Text { get; set; } = "Education is a lifelong journey";

        [MaxLength(100)]
        public string Belief4Title { get; set; } = "Practical Application";

        [MaxLength(300)]
        public string Belief4Text { get; set; } = "Knowledge should transform lives";

        // ── CTA ──────────────────────────────────────────────────
        [MaxLength(200)]
        public string CtaHeading { get; set; } = "Ready to Join Our Community?";

        [MaxLength(300)]
        public string CtaSubtext { get; set; } = "Experience the difference that passionate, personalized education can make";
    }
}
