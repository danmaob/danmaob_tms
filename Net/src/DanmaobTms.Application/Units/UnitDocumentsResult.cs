using System.Collections.Generic;
using DanmaobTms.Application.Documents;

namespace DanmaobTms.Application.Units;

public sealed record UnitDocumentsResult(UnitCommandStatus Status, IReadOnlyList<DocumentExpiry> Documents);
