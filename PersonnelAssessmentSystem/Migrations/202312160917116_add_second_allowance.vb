Imports System
Imports System.Data.Entity.Migrations
Imports Microsoft.VisualBasic

Namespace Migrations
    Public Partial Class add_second_allowance
        Inherits DbMigration
    
        Public Overrides Sub Up()
            AddColumn("dbo.会計連動手当", "時間外労働時間2", Function(c) c.Int(nullable := False))
            AddColumn("dbo.会計連動手当", "割増率", Function(c) c.Decimal(nullable:=False, precision:=18, scale:=2, defaultValue:=1.25))
            AddColumn("dbo.会計連動手当", "割増率2", Function(c) c.Decimal(nullable:=False, precision:=18, scale:=2, defaultValue:=0))
        End Sub
        
        Public Overrides Sub Down()
            DropColumn("dbo.会計連動手当", "割増率2")
            DropColumn("dbo.会計連動手当", "割増率")
            DropColumn("dbo.会計連動手当", "時間外労働時間2")
        End Sub
    End Class
End Namespace
