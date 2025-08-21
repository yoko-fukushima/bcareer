INSERT INTO AspNetUsers(
	事業所SEQ,
	認証キー,
	姓, 名,
	姓カナ, 名カナ,
	性別,
	生年月日,
	入社年月日,
	メール受信区分,
	ログイン回数,
	削除フラグ,
	Email,
	EmailConfirmed,
	PasswordHash,
	SecurityStamp,
	PhoneNumber,
	PhoneNumberConfirmed,
	TwoFactorEnabled,
	LockoutEnabled,
	AccessFailedCount,
	UserName
	)
VALUES (
	0,
	'abc',
	'アドミン', 'アドミン',
	'アドミン', 'アドミン',
	1,
	'9999/12/31 0:00:00',
	'9999/12/31 0:00:00',
	1,
	0,
	0,
	'admin@example.com',
	1,
	'AFeSx9tL0Uxk/z6MxDHi5Bytv0NQL2CqehTc7qFypyaMONw1DEyojjA589q6rspc4g==',
	'84664fd4-c6f8-4ea9-a2cf-ce6639382e78',
	'000-0000-0000',
	0,
	0,
	0,
	0,
	'admin'
);

INSERT INTO AspNetRoles(Name) VALUES ('General');
INSERT INTO AspNetRoles(Name) VALUES ('Admin');
INSERT INTO AspNetRoles(Name) VALUES ('Master');

INSERT INTO AspNetUserRoles(
	UserId,
	RoleId
	)
VALUES (
	1,
	3
);