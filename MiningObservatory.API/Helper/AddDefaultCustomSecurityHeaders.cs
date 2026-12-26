namespace MiningObservatory.API.Helper
{
    public static class AddDefaultCustomSecurityHeaders
    {
        public static HeaderPolicyCollection AddDefaultFnrcSecurityHeaders(this HeaderPolicyCollection policies)
        {
            // حماية من تحميل الصفحة ضمن iframe
            policies.AddFrameOptionsDeny();

            // منع المتصفح من محاولة "تخمين" نوع الملفات
            policies.AddContentTypeOptionsNoSniff();

            // فرض استخدام HTTPS
            policies.AddStrictTransportSecurityMaxAge();

            // حماية خصوصية الروابط عند التنقل بين المواقع
            policies.AddReferrerPolicyStrictOriginWhenCrossOrigin();

            // إخفاء معلومات الخادم
            policies.RemoveServerHeader();

            // سياسة أمنية عامة للمحتوى
            policies.AddContentSecurityPolicy(builder =>
            {
                builder.AddDefaultSrc().Self();
                builder.AddObjectSrc().None();
                builder.AddFormAction().Self();
                builder.AddFrameAncestors().None();

                builder.AddScriptSrc().Self();
                builder.AddStyleSrc().Self().UnsafeInline();
                builder.AddFontSrc().Self();
                builder.AddImgSrc().Self().Data();  // الصور من نفس الموقع وبيانات base64
                builder.AddMediaSrc().Self();       // السماح للفيديوهات والصوتيات من الخادم
            });

            // سياسة تشغيل المتصفح (COOP)
            policies.AddCrossOriginOpenerPolicy(builder =>
            {
                builder.SameOrigin(); // يقيّد الوصول بين النوافذ المختلفة
            });

            // سياسة تضمين الموارد (COEP)
            policies.AddCrossOriginEmbedderPolicy(builder =>
            {
                builder.Credentialless(); // وضع مفضّل مع Angular/React
            });

            // ✅ سياسة الموارد (CORP) تسمح بالتحميل من دومينات مختلفة
            policies.AddCrossOriginResourcePolicy(builder =>
            {
                builder.CrossOrigin(); // ✅ هذا هو الفرق المهم
            });

            return policies;
        }

    }
}
