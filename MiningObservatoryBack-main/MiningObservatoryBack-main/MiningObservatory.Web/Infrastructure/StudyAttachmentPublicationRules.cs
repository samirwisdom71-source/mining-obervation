using MiningObservatory.DAL.Entities;

namespace MiningObservatory.Web.Infrastructure;

/// <summary>
/// Central rule for whether a study attachment may be shown to the public.
/// Extracted so the behaviour is unit-testable and used by the public content loader.
/// </summary>
public static class StudyAttachmentPublicationRules
{
    /// <summary>
    /// An attachment is publicly visible only when it is marked visible AND either it does not
    /// require PDF conversion (e.g. an already-viewable PDF/image/doc) or a published PDF exists
    /// (PublicationStatus == Published). A PowerPoint awaiting conversion stays hidden until a
    /// published PDF replacement is provided.
    /// </summary>
    public static bool IsPubliclyVisible(bool visible, StudyAttachmentPublicationStatus status, bool requiresPdfConversion)
        => visible && (status == StudyAttachmentPublicationStatus.Published || !requiresPdfConversion);
}
