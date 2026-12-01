using AidAmena.BLL.DTOs.Admin;

namespace AidAmena.BLL.Services.Implementation
{
    public sealed class AdminDataStore
    {
        public object SyncLock { get; } = new();
        public List<AdminUserDto> Users { get; }
        public List<AdminArtisanDto> Artisans { get; }
        public List<AdminServiceDto> Services { get; }
        public List<AdminOrderDto> Orders { get; }
        public List<AdminPaymentDto> Payments { get; }
        public List<AdminReviewDto> Reviews { get; }
        public List<AdminComplaintDto> Complaints { get; }
        public AdminSettingsDto Settings { get; }

        public AdminDataStore()
        {
            Users = SeedUsers();
            Artisans = SeedArtisans();
            Services = SeedServices();
            Orders = SeedOrders();
            Payments = SeedPayments();
            Reviews = SeedReviews();
            Complaints = SeedComplaints();
            Settings = new AdminSettingsDto();
        }

        private static List<AdminUserDto> SeedUsers() => new()
        {
            new AdminUserDto
            {
                Id = "USR-1", Name = "Sara Hassan", NameAr = "سارة حسن", Handle = "sara.carpentry",
                Phone = "+20 100 482 9132", Email = "sara.hassan@aidamena.eg",
                Role = "Artisan", RoleLabel = "Artisan (Carpentry)", RoleLabelAr = "حرفية (نجارة)", RoleIcon = "handyman",
                Zone = "Maadi, Cairo", ZoneAr = "المعادي، القاهرة", JoinDate = "08 Mar 2024",
                LastActive = "Active 12m ago", LastActiveAr = "نشطة منذ 12 دقيقة",
                OrdersCount = 112, Status = "Active", IsVerified = true, AvatarPath = "/assets/img/u1.jpg"
            },
            new AdminUserDto
            {
                Id = "USR-2", Name = "Tarek Mansour", NameAr = "طارق منصور", Handle = "tarek.elec",
                Phone = "+20 112 309 4410", Email = "tarek.mansour@aidamena.eg",
                Role = "Artisan", RoleLabel = "Artisan (Electrical)", RoleLabelAr = "حرفي (كهرباء)", RoleIcon = "electric_bolt",
                Zone = "Nasr City, Cairo", ZoneAr = "مدينة نصر، القاهرة", JoinDate = "19 Jan 2024",
                LastActive = "Suspended 3d ago", LastActiveAr = "موقوف منذ 3 أيام",
                OrdersCount = 47, Status = "Suspended", IsVerified = false, AvatarPath = "/assets/img/u2.jpg"
            },
            new AdminUserDto
            {
                Id = "USR-3", Name = "Karim El-Masry", NameAr = "كريم المصري", Handle = "karim.m",
                Phone = "+20 109 874 2215", Email = "karim.masry@gmail.com",
                Role = "Customer", RoleLabel = "Customer", RoleLabelAr = "عميل", RoleIcon = "person",
                Zone = "New Cairo, Tagamoa", ZoneAr = "القاهرة الجديدة، التجمع", JoinDate = "14 May 2024",
                LastActive = "Active 2h ago", LastActiveAr = "نشط منذ ساعتين",
                OrdersCount = 19, Status = "Active", IsVerified = true, AvatarPath = "/assets/img/u3.jpg"
            },
            new AdminUserDto
            {
                Id = "USR-4", Name = "Nourhan Adel", NameAr = "نورهان عادل", Handle = "nourhan.a",
                Phone = "+20 122 511 9043", Email = "nourhan.adel@outlook.com",
                Role = "Customer", RoleLabel = "Customer", RoleLabelAr = "عميلة", RoleIcon = "person",
                Zone = "Heliopolis, Cairo", ZoneAr = "مصر الجديدة، القاهرة", JoinDate = "02 Aug 2024",
                LastActive = "Active today", LastActiveAr = "نشطة اليوم",
                OrdersCount = 8, Status = "Active", IsVerified = true, AvatarPath = "/assets/img/u4.jpg"
            },
            new AdminUserDto
            {
                Id = "USR-5", Name = "Mahmoud El-Sayed", NameAr = "محمود السيد", Handle = "mahmoud.plumb",
                Phone = "+20 101 998 3321", Email = "mahmoud.sayed@aidamena.eg",
                Role = "Artisan", RoleLabel = "Artisan (Plumbing)", RoleLabelAr = "حرفي (سباكة)", RoleIcon = "water_drop",
                Zone = "Dokki, Giza", ZoneAr = "الدقي، الجيزة", JoinDate = "11 Nov 2023",
                LastActive = "Active 5m ago", LastActiveAr = "نشط منذ 5 دقائق",
                OrdersCount = 215, Status = "Active", IsVerified = true, AvatarPath = "/assets/img/u5.jpg"
            },
            new AdminUserDto
            {
                Id = "USR-6", Name = "Youssef El-Sayed", NameAr = "يوسف السيد", Handle = "youssef.s",
                Phone = "+20 115 620 7781", Email = "youssef.s@gmail.com",
                Role = "Customer", RoleLabel = "Customer", RoleLabelAr = "عميل", RoleIcon = "person",
                Zone = "Smouha, Alexandria", ZoneAr = "سموحة، الإسكندرية", JoinDate = "23 Sep 2024",
                LastActive = "Active 1d ago", LastActiveAr = "نشط منذ يوم",
                OrdersCount = 14, Status = "Active", IsVerified = true, AvatarPath = "/assets/img/u6.jpg"
            }
        };

        private static List<AdminArtisanDto> SeedArtisans() => new()
        {
            new AdminArtisanDto
            {
                Id = "ART-1", Name = "Mahmoud El-Sayed", NameAr = "محمود السيد عبد الله",
                Profession = "Master Plumber", ProfessionAr = "سباك محترف",
                Location = "Maadi, Cairo", LocationAr = "المعادي، القاهرة",
                NationalId = "28904120102831", SubmittedAt = "Submitted 18m ago", SubmittedAtAr = "مُقدّم منذ 18 دقيقة",
                ExperienceYears = 9, AvatarPath = "/assets/img/a1.jpg",
                FrontIdPath = "/assets/img/a1f.jpg", BackIdPath = "/assets/img/a1b.jpg", Status = "pending"
            },
            new AdminArtisanDto
            {
                Id = "ART-2", Name = "Tarek El-Gendy", NameAr = "طارق الجندي",
                Profession = "HVAC & AC Specialist", ProfessionAr = "فني تكييف وتبريد",
                Location = "Nasr City, Cairo", LocationAr = "مدينة نصر، القاهرة",
                NationalId = "29108210104412", SubmittedAt = "Submitted 1h ago", SubmittedAtAr = "مُقدّم منذ ساعة",
                ExperienceYears = 7, AvatarPath = "/assets/img/a2.jpg",
                FrontIdPath = "/assets/img/a2f.jpg", BackIdPath = "/assets/img/a2b.jpg", Status = "pending"
            },
            new AdminArtisanDto
            {
                Id = "ART-3", Name = "Karim Fawzy", NameAr = "كريم فوزي",
                Profession = "Electrical Engineer", ProfessionAr = "كهربائي منازل",
                Location = "Dokki, Giza", LocationAr = "الدقي، الجيزة",
                NationalId = "29402152101195", SubmittedAt = "Submitted 2h ago", SubmittedAtAr = "مُقدّم منذ ساعتين",
                ExperienceYears = 6, AvatarPath = "/assets/img/a3.jpg",
                FrontIdPath = "/assets/img/a3f.jpg", BackIdPath = "/assets/img/a3b.jpg", Status = "pending"
            },
            new AdminArtisanDto
            {
                Id = "ART-4", Name = "Ahmed Mostafa", NameAr = "أحمد مصطفى",
                Profession = "Master Carpenter", ProfessionAr = "نجار ديكور",
                Location = "Heliopolis, Cairo", LocationAr = "مصر الجديدة، القاهرة",
                NationalId = "28511030103924", SubmittedAt = "Submitted 4h ago", SubmittedAtAr = "مُقدّم منذ 4 ساعات",
                ExperienceYears = 12, AvatarPath = "/assets/img/a4.jpg",
                FrontIdPath = "/assets/img/a4f.jpg", BackIdPath = "/assets/img/a4b.jpg", Status = "pending"
            },
            new AdminArtisanDto
            {
                Id = "ART-5", Name = "Yasser Al-Masry", NameAr = "ياسر المصري",
                Profession = "Interior Painter", ProfessionAr = "نقاش وتشطيبات",
                Location = "Smouha, Alexandria", LocationAr = "سموحة، الإسكندرية",
                NationalId = "29006190201843", SubmittedAt = "Submitted 6h ago", SubmittedAtAr = "مُقدّم منذ 6 ساعات",
                ExperienceYears = 8, AvatarPath = "/assets/img/a5.jpg",
                FrontIdPath = "/assets/img/a5f.jpg", BackIdPath = "/assets/img/a5b.jpg", Status = "pending"
            },
            new AdminArtisanDto
            {
                Id = "ART-6", Name = "Hossam El-Din", NameAr = "حسام الدين",
                Profession = "Plumbing & Sanitary", ProfessionAr = "سباكة وصحي",
                Location = "6th of October, Giza", LocationAr = "6 أكتوبر، الجيزة",
                NationalId = "29309102105521", SubmittedAt = "Submitted yesterday", SubmittedAtAr = "مُقدّم بالأمس",
                ExperienceYears = 5, AvatarPath = "/assets/img/a6.jpg",
                FrontIdPath = "/assets/img/a6f.jpg", BackIdPath = "/assets/img/a6b.jpg", Status = "pending"
            }
        };

        private static List<AdminServiceDto> SeedServices() => new()
        {
            new AdminServiceDto
            {
                Id = "svc-plumbing", Code = "PLM-01", Name = "Plumbing & Sanitary", NameAr = "السباكة والأعمال الصحية",
                Category = "Sanitary & Wet", CategoryAr = "أعمال صحية", FilterKey = "sanitary",
                Description = "Leak detection, mixer installation, drainage clearing & water heater connections.",
                DescriptionAr = "كشف التسريبات، تركيب الخلاطات، تسليك الصرف وتوصيل السخانات.",
                Icon = "water_drop", BasePrice = 250m, SubServicesCount = 8,
                Tags = new() { "Leak Detection", "Pipe Sockets" }, TagsAr = new() { "كشف التسربات", "توصيلات المواسير" }, IsActive = true
            },
            new AdminServiceDto
            {
                Id = "svc-electrical", Code = "ELC-02", Name = "Electrical Works", NameAr = "أعمال الكهرباء",
                Category = "Power & Grid", CategoryAr = "كهرباء وتمديدات", FilterKey = "power",
                Description = "Breaker panels, short-circuit diagnostics, lighting fixtures & smart switches.",
                DescriptionAr = "لوحات القواطع، فحص الأعطال، تركيب الإضاءة والمفاتيح الذكية.",
                Icon = "electric_bolt", BasePrice = 300m, SubServicesCount = 11,
                Tags = new() { "Breaker Panels", "Smart Switches" }, TagsAr = new() { "لوحات القواطع", "مفاتيح ذكية" }, IsActive = true
            },
            new AdminServiceDto
            {
                Id = "svc-hvac", Code = "HVC-03", Name = "HVAC & Air Conditioning", NameAr = "التكييف والتبريد",
                Category = "HVAC Climate", CategoryAr = "تبريد وفريون", FilterKey = "hvac",
                Description = "Deep coil cleaning, Freon recharge, compressor diagnostics & split installation.",
                DescriptionAr = "تنظيف عميق، شحن فريون، فحص الضاغط وتركيب الوحدات.",
                Icon = "ac_unit", BasePrice = 400m, SubServicesCount = 6,
                Tags = new() { "Freon Refill", "Split Deep Wash" }, TagsAr = new() { "شحن فريون", "غسيل تكييف" }, IsActive = true
            },
            new AdminServiceDto
            {
                Id = "svc-carpentry", Code = "CRP-04", Name = "Carpentry & Doors", NameAr = "النجارة والأبواب",
                Category = "Structural & Wood", CategoryAr = "أعمال خشبية", FilterKey = "structural",
                Description = "Door hinges, lock replacements, wardrobe repair & custom kitchen cabinet tuning.",
                DescriptionAr = "إصلاح المفصلات، تغيير الكوالين، صيانة الدواليب والمطابخ.",
                Icon = "handyman", BasePrice = 280m, SubServicesCount = 9,
                Tags = new() { "Furniture Assembly", "Door Locks" }, TagsAr = new() { "تجميع الأثاث", "أقفال الأبواب" }, IsActive = true
            },
            new AdminServiceDto
            {
                Id = "svc-painting", Code = "PNT-05", Name = "Painting & Finishing", NameAr = "الدهانات والتشطيبات",
                Category = "Finishes & Paint", CategoryAr = "تشطيبات", FilterKey = "finishes",
                Description = "Wall putty, dampness treatment, interior repainting & gypsum board touch-ups.",
                DescriptionAr = "معجون الحوائط، معالجة الرطوبة، دهانات داخلية وترميم الجبس.",
                Icon = "format_paint", BasePrice = 350m, SubServicesCount = 5,
                Tags = new() { "Wall Putty", "Wallpaper" }, TagsAr = new() { "معجون الحوائط", "ورق حائط" }, IsActive = true
            },
            new AdminServiceDto
            {
                Id = "svc-appliances", Code = "APL-06", Name = "Home Cleaning", NameAr = "تنظيف المنازل",
                Category = "Hygiene & Sanitize", CategoryAr = "النظافة والتعقيم", FilterKey = "hygiene",
                Description = "Deep eco-cleaning for apartments and villas, steam fabric extraction & sanitization.",
                DescriptionAr = "تنظيف عميق للشقق والفيلات، استخلاص البخار للأقمشة والتعقيم.",
                Icon = "cleaning_services", BasePrice = 180m, SubServicesCount = 7,
                Tags = new() { "Steam Carpet", "Villa Deep Scrub" }, TagsAr = new() { "تنظيف السجاد", "غسيل الفيلا" }, IsActive = false
            }
        };

        private static List<AdminOrderDto> SeedOrders() => new()
        {
            new AdminOrderDto
            {
                Id = "ORD-4821", TimeAgo = "12 mins ago", TimeAgoAr = "منذ 12 دقيقة",
                Title = "Plumbing Leak Fix", TitleAr = "إصلاح تسريب سباكة",
                SubTitle = "New Cairo • Tagamoa", SubTitleAr = "القاهرة الجديدة • التجمع",
                Icon = "water_drop", IconColor = "mint", CustomerName = "Karim Mansour",
                TechName = "Mahmoud El-Sayed", TechLocation = "Maadi -> Tagamoa (4.2 km)", TechPhoto = "/assets/img/o1.jpg",
                StatusKey = "progress", StatusLabel = "In Progress", StatusLabelAr = "قيد التنفيذ", Amount = 450m
            },
            new AdminOrderDto
            {
                Id = "ORD-4820", TimeAgo = "45 mins ago", TimeAgoAr = "منذ 45 دقيقة",
                Title = "AC Deep Cleaning", TitleAr = "تنظيف عميق للمكيف",
                SubTitle = "Nasr City • Makram", SubTitleAr = "مدينة نصر • مكرم",
                Icon = "ac_unit", IconColor = "", CustomerName = "Laila Sherif",
                TechName = "Tarek El-Gendy", TechLocation = "Nasr City (1.8 km)", TechPhoto = "/assets/img/o2.jpg",
                StatusKey = "completed", StatusLabel = "Completed", StatusLabelAr = "مكتمل", Amount = 820m
            },
            new AdminOrderDto
            {
                Id = "ORD-4819", TimeAgo = "1 hr ago", TimeAgoAr = "منذ ساعة",
                Title = "Main Breaker Tripping", TitleAr = "فصل القاطع الرئيسي",
                SubTitle = "Dokki • Giza", SubTitleAr = "الدقي • الجيزة",
                Icon = "electric_bolt", IconColor = "amber", CustomerName = "Omar El-Ghamry",
                TechName = "Karim Fawzy", TechLocation = "Dokki (0.9 km)", TechPhoto = "/assets/img/o3.jpg",
                StatusKey = "offers", StatusLabel = "Pending Offers (3)", StatusLabelAr = "عروض معلقة (3)", Amount = 600m
            },
            new AdminOrderDto
            {
                Id = "ORD-4818", TimeAgo = "3 hrs ago", TimeAgoAr = "منذ 3 ساعات",
                Title = "Door Hinges & Lock Repair", TitleAr = "إصلاح المفصلات والقفل",
                SubTitle = "Smouha • Alexandria", SubTitleAr = "سموحة • الإسكندرية",
                Icon = "handyman", IconColor = "", CustomerName = "Heba Tarek",
                TechName = "Ahmed Mostafa", TechLocation = "Smouha (2.1 km)", TechPhoto = "/assets/img/a4.jpg",
                StatusKey = "completed", StatusLabel = "Completed", StatusLabelAr = "مكتمل", Amount = 350m
            },
            new AdminOrderDto
            {
                Id = "ORD-4817", TimeAgo = "5 hrs ago", TimeAgoAr = "منذ 5 ساعات",
                Title = "Water Heater Thermostat", TitleAr = "تغيير ترموستات سخان",
                SubTitle = "Heliopolis • Korba", SubTitleAr = "مصر الجديدة • الكوربة",
                Icon = "water_drop", IconColor = "mint", CustomerName = "Nourhan Adel",
                TechName = "Hossam El-Din", TechLocation = "Heliopolis (3.4 km)", TechPhoto = "/assets/img/a6.jpg",
                StatusKey = "cancelled", StatusLabel = "Cancelled", StatusLabelAr = "ملغي", Amount = 290m
            }
        };

        private static List<AdminPaymentDto> SeedPayments() => new()
        {
            new AdminPaymentDto
            {
                Id = "PAY-9041", OrderId = "ORD-4821", ArtisanName = "Mahmoud El-Sayed", ArtisanNameAr = "محمود السيد",
                AvatarPath = "/assets/img/p1.jpg", Method = "InstaPay", Date = "28 Nov 2026",
                GrossAmount = 450m, CommissionAmount = 67.5m, NetPayout = 382.5m,
                Status = "escrow", StatusLabel = "In Escrow", StatusLabelAr = "في الضمان"
            },
            new AdminPaymentDto
            {
                Id = "PAY-9040", OrderId = "ORD-4820", ArtisanName = "Tarek El-Gendy", ArtisanNameAr = "طارق الجندي",
                AvatarPath = "/assets/img/p2.jpg", Method = "Fawry Pay", Date = "28 Nov 2026",
                GrossAmount = 820m, CommissionAmount = 123m, NetPayout = 697m,
                Status = "settled", StatusLabel = "Settled", StatusLabelAr = "تمت التسوية"
            },
            new AdminPaymentDto
            {
                Id = "PAY-9039", OrderId = "ORD-4818", ArtisanName = "Ahmed Mostafa", ArtisanNameAr = "أحمد مصطفى",
                AvatarPath = "/assets/img/p3.jpg", Method = "Cash + Wallet", Date = "27 Nov 2026",
                GrossAmount = 350m, CommissionAmount = 52.5m, NetPayout = 297.5m,
                Status = "pending", StatusLabel = "Payout Pending", StatusLabelAr = "بانتظار التحويل"
            }
        };

        private static List<AdminReviewDto> SeedReviews() => new()
        {
            new AdminReviewDto
            {
                Id = "REV-101", CustomerName = "Noura El-Sharif", CustomerNameAr = "نورا الشريف", CustomerAvatar = "/assets/img/r1.jpg",
                ArtisanName = "Mahmoud El-Sayed", ArtisanNameAr = "محمود السيد", ServiceName = "Plumbing & Sanitary", ServiceNameAr = "السباكة",
                OrderId = "ORD-4820", Rating = 5, CreatedAt = "2 hours ago",
                Comment = "Arrived on time, fixed the kitchen sink leak cleanly, and explained how to maintain the valve.",
                CommentAr = "وصل في الموعد وأصلح تسريب حوض المطبخ باحترافية ونظافة.",
                IsHidden = false, IsFlagged = false
            },
            new AdminReviewDto
            {
                Id = "REV-102", CustomerName = "Abdullah Gamal", CustomerNameAr = "عبد الله جمال", CustomerAvatar = "/assets/img/r2.jpg",
                ArtisanName = "Tarek El-Gendy", ArtisanNameAr = "طارق الجندي", ServiceName = "HVAC & AC", ServiceNameAr = "التكييف",
                OrderId = "ORD-4812", Rating = 4, CreatedAt = "5 hours ago",
                Comment = "Good AC cleaning service, cooling improved noticeably after Freon check.",
                CommentAr = "خدمة تنظيف ممتازة للمكيف وتحسن التبريد بشكل ملحوظ.",
                IsHidden = false, IsFlagged = false
            },
            new AdminReviewDto
            {
                Id = "REV-103", CustomerName = "Reem Khaled", CustomerNameAr = "ريم خالد", CustomerAvatar = "/assets/img/r3.jpg",
                ArtisanName = "Karim Fawzy", ArtisanNameAr = "كريم فوزي", ServiceName = "Electrical Works", ServiceNameAr = "الكهرباء",
                OrderId = "ORD-4799", Rating = 2, CreatedAt = "Yesterday",
                Comment = "Technician arrived 45 minutes late without calling ahead. Work quality was acceptable.",
                CommentAr = "تأخر الفني 45 دقيقة عن الموعد دون إشعار مسبق.",
                IsHidden = false, IsFlagged = true
            },
            new AdminReviewDto
            {
                Id = "REV-104", CustomerName = "Yasser Reda", CustomerNameAr = "ياسر رضا", CustomerAvatar = "/assets/img/r4.jpg",
                ArtisanName = "Ahmed Mostafa", ArtisanNameAr = "أحمد مصطفى", ServiceName = "Carpentry", ServiceNameAr = "النجارة",
                OrderId = "ORD-4785", Rating = 5, CreatedAt = "2 days ago",
                Comment = "Excellent craftsmanship on our balcony door hinges and lock alignment.",
                CommentAr = "شغل ممتاز ودقيق في ضبط مفصلات وقفل باب البلكونة.",
                IsHidden = false, IsFlagged = false
            }
        };

        private static List<AdminComplaintDto> SeedComplaints() => new()
        {
            new AdminComplaintDto
            {
                Id = "CMP-301", OrderId = "ORD-4804", IssueType = "Billing Overcharge Dispute", IssueTypeAr = "نزاع على زيادة التكلفة",
                Priority = "high", CustomerName = "Laila Al-Zahrani", CustomerAvatar = "/assets/img/c1.jpg",
                ArtisanName = "Fahad Al-Bishi", ArtisanAvatar = "/assets/img/c2.jpg",
                Description = "Customer reports extra 200 EGP charged for spare parts without prior in-app approval.",
                DescriptionAr = "أبلغت العميلة عن تحصيل 200 جنيه إضافية لقطع غيار دون موافقة مسبقة عبر التطبيق.",
                DisputedAmount = 200m, CreatedAt = "35 mins ago", Status = "open"
            },
            new AdminComplaintDto
            {
                Id = "CMP-302", OrderId = "ORD-4791", IssueType = "Incomplete Repair Follow-up", IssueTypeAr = "عدم اكتمال الإصلاح",
                Priority = "medium", CustomerName = "Salma Nabil", CustomerAvatar = "/assets/img/c3.jpg",
                ArtisanName = "Kamal Haddad", ArtisanAvatar = "/assets/img/c4.jpg",
                Description = "Leak reappeared 24 hours after pipe sealing; customer requests free warranty revisit.",
                DescriptionAr = "عاد التسريب بعد 24 ساعة من الصيانة؛ العميلة تطلب إعادة زيارة مجانية ضمن الضمان.",
                DisputedAmount = 450m, CreatedAt = "3 hours ago", Status = "open"
            },
            new AdminComplaintDto
            {
                Id = "CMP-303", OrderId = "ORD-4760", IssueType = "Late Cancellation Fee", IssueTypeAr = "رسوم إلغاء متأخر",
                Priority = "resolved", CustomerName = "Hossam Samir", CustomerAvatar = "/assets/img/c5.jpg",
                ArtisanName = "Mahmoud El-Sayed", ArtisanAvatar = "/assets/img/c6.jpg",
                Description = "Dispute over 50 EGP cancellation fee after artisan was stuck in traffic.",
                DescriptionAr = "نزاع حول رسوم إلغاء 50 جنيهًا بسبب تأخر الحرفي في الزحام.",
                DisputedAmount = 50m, CreatedAt = "Yesterday", Status = "resolved",
                SelectedOutcome = "Full Refund to Customer", AdminNote = "Verified GPS delay; refunded 50 EGP to wallet."
            }
        };
    }
}
