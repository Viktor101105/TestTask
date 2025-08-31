ALTER TABLE dbo.persons
ADD CONSTRAINT FK_persons_status FOREIGN KEY ([status]) REFERENCES dbo.status([id]);

ALTER TABLE dbo.persons
ADD CONSTRAINT FK_persons_deps FOREIGN KEY ([id_dep]) REFERENCES dbo.deps([id]);

ALTER TABLE dbo.persons
ADD CONSTRAINT FK_persons_posts FOREIGN KEY ([id_post]) REFERENCES dbo.posts([id]);