-- Creates the database, the Accounts table and its first data.
-- Safe to run again: it skips anything that already exists.

if db_id('LabPracticeDB') is null
    create database LabPracticeDB
go

use LabPracticeDB
go

if object_id('Accounts') is null
begin
    create table Accounts
    (
        AccId int identity(1,1) primary key check (AccId > 0),
        FullName nvarchar(100) not null,
        Deposit decimal(18,2) not null check (Deposit > 0),
        DateOfBirth date not null default getdate()
    )

    insert into Accounts (FullName,Deposit,DateOfBirth)
    values ('Jaamac',100,getdate()),
    ('Ali Ahmed',200,getdate()),
    ('Sara Ali',300,getdate())
end
go

select * from Accounts
