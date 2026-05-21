namespace Domain.Enums;

public enum ClientStatus
{
    New = 1,
    Active,
    InProgress,
    Completed,
    Archived
}

public enum HouseType
{
    OneFloor = 1,
    TwoFloor,
    Townhouse,
    Cottage,
    Villa
}

public enum HouseProjectStatus
{
    Planning = 1,
    Designing,
    Building,
    Paused,
    Completed,
    Cancelled
}

public enum MaterialType
{
    Brick = 1,
    Concrete,
    Wood,
    Mixed
}

public enum ConstructionStageStatus
{
    NotStarted = 1,
    InProgress,
    Completed,
    Delayed
}

public enum TaskPriority
{
    Low = 1,
    Medium,
    High,
    Critical
}

public enum TaskItemStatus
{
    Todo = 1,
    InProgress,
    Done,
    Cancelled
}

public enum PaymentMethod
{
    Cash = 1,
    Card,
    BankTransfer
}

public enum PaymentStatus
{
    Pending = 1,
    Paid,
    Failed,
    Refunded
}

public enum DocumentType
{
    Contract = 1,
    Blueprint,
    Invoice,
    Receipt,
    Other
}

