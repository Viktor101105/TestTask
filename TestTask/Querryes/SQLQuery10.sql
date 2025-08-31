INSERT INTO dbo.persons
    (id, first_name, second_name, last_name, date_employ, date_uneploy, status, id_dep, id_post)
VALUES
    (2, N'Иван',    N'Иванович',   N'Петров',    '2020-05-15', NULL, 1, 2, 3),
    (3, N'Мария',   N'Сергеевна',  N'Кузнецова', '2019-09-01', NULL, 1, 1, 4),
    (4, N'Алексей', N'Павлович',   N'Сидоров',   '2021-03-10', '2023-01-15', 2, 3, 2),
    (5, N'Елена',   N'Викторовна', N'Соколова',  '2022-07-20', NULL, 1, 2, 5);