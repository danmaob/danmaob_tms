namespace DanmaobTms.Application.Branches;

public sealed record BranchCommandResult(BranchCommandStatus Status, BranchSummary? Branch);
