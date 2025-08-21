Imports System
Imports System.Data.Entity.Migrations
Imports Microsoft.VisualBasic

Namespace Migrations
    Public Partial Class changebonuspaymentmonthdecimal
        Inherits DbMigration
    
        Public Overrides Sub Up()
            AlterColumn("dbo.キャリアパス", "賞与支払い月数", Function(c) c.Decimal(nullable := False, precision := 18, scale := 2))
            AlterColumn("dbo.会計シミュレーション", "賞与支払い月数", Function(c) c.Decimal(nullable := False, precision := 18, scale := 2))
        End Sub
        
        Public Overrides Sub Down()
            AlterColumn("dbo.会計シミュレーション", "賞与支払い月数", Function(c) c.Int(nullable := False))
            AlterColumn("dbo.キャリアパス", "賞与支払い月数", Function(c) c.Int(nullable := False))
        End Sub
    End Class
End Namespace
