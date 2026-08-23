CREATE DATABASE RiftboundTracker
GO

USE RiftboundTracker
Go

CREATE TABLE [Sets]
(
SetId INT PRIMARY KEY IDENTITY,
[Name] VARCHAR(100) NOT NULL,
Acronym VARCHAR(10) NOT NULL UNIQUE,
ReleaseDate DATE 
)

EXEC sp_rename 'Sets.Name', 'Sets.SetName', 'COLUMN';

ALTER TABLE [Sets]
ADD CardsCount INT NOT NULL;

CREATE TABLE Cards
(
CardId INT PRIMARY KEY IDENTITY,
CardName VARCHAR(50) NOT NULL,
SetId INT FOREIGN KEY REFERENCES [Sets](SetId) NOT NULL,
SequenceNumber INT NOT NULL,
CardType VARCHAR(20) NOT NULL,
EnergyCost INT NULL,
PowerCost INT NULL,
Might INT NULL,
Effect VARCHAR(MAX) NULL,

CONSTRAINT UQ_Cards_Set_Sequence UNIQUE (SetId, SequenceNumber)
)

ALTER TABLE Cards
ADD Rarity VARCHAR(25) NOT NULL,
    IsFoil BIT NOT NULL DEFAULT 0,
    IsAltArt BIT NOT NULL DEFAULT 0,
    IsSigned BIT NOT NULL DEFAULT 0,
    VariantSuffix VARCHAR(5) NULL

ALTER TABLE Cards
    DROP CONSTRAINT UQ_Cards_Set_Sequence;

ALTER TABLE Cards
    DROP CONSTRAINT DF__Cards__IsFoil__5AEE82B9;

ALTER TABLE Cards
DROP COLUMN IsFoil;

ALTER TABLE Cards
    ADD CONSTRAINT UQ_Cards_Set_Sequence_Variant UNIQUE (SetId, SequenceNumber, VariantSuffix);

EXEC sp_rename 'Sets.[Sets.SetName]', 'SetName', 'COLUMN';

CREATE TABLE CollectionEntries
(
    CardId INT PRIMARY KEY FOREIGN KEY REFERENCES Cards(CardId),
    Quantity INT NOT NULL DEFAULT 0,
    FoilQuantity INT NOT NULL DEFAULT 0
)