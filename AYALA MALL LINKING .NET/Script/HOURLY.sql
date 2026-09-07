USE [TRAINING]
GO

/****** Object:  Table [dbo].[HOURLY]    Script Date: 1/28/2016 11:18:23 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[HOURLY](
	[TRANDATE] [nvarchar](50) NULL,
	[HOUR] [nvarchar](50) NULL,
	[SALES] [nvarchar](50) NULL,
	[TRANCNT] [nvarchar](50) NULL,
	[TENTNAME] [nvarchar](50) NULL,
	[TERMNUM] [nvarchar](50) NULL
) ON [PRIMARY]

GO

