namespace Lecture_35;

public record StringComparisonResult
(
    bool ReferenceEquality,
    bool ValueEquality,
    bool CultureAwareComparison,
    bool OrdinalComparison
);
