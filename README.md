A small SQLite clone in C#. Based on [Let's Build a Simple Database](https://cstack.github.io/db_tutorial/).
 
Everything lives in one file, stored as a B-tree of 4 KB pages.
Supports transactions with rollback journal and multiple indexes.
 
## Setup
 
Needs .NET 10 (the flake has it: `nix develop`).

```
dotnet run -- mydb.db
```
 
The file name is required. It's created if it doesn't exist.
 
## Commands
 
```
insert 1 alice alice@example.com
select
begin
commit
rollback
.btree
.index
.constants
.dirty
.exit
```
 
Rows are `id username email`, no spaces inside values. Ids are unique and `select` returns rows sorted by id. Username is max 32 bytes, email max 255.
`.index` prints the username index, `.dirty` pages not written yet.

Each statement is written to disk when it finishes. Between `begin` and `commit` nothing is written until `commit`, and `rollback` (or `.exit`) throws those changes away.
A rollback journal (`mydb.db.journal`) undoes a commit that was cut short the next time the file is opened. Statement that fails is undone too.
 
## Tests
 
```
dotnet test database.tests
```

## Limits

One table, no delete, no update, no where. At most 100 pages per file. One program at a time per file.
