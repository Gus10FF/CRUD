create database eletiva

   create login Gus with password='123qwe';
   create user Gus from login Gus;
   exec sp_addrolemember 'DB_DATAREADER', 'usuario';
   exec sp_addrolemember 'DB_DATAWRITER', 'usuario';

create table lancamentos
(
idLancamento INT IDENTITY(1,1) PRIMARY KEY,
descricao varchar(100) not null,
valor varchar(7) not null,
dataLancamento datetime not null,
tipo varchar(7) not null constraint ck_tipo check(tipo in ('Entrada','Saída')) constraint df_tipo default 'Entrada',
)
select * from lancamentos











