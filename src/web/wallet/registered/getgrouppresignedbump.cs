using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using com.genexus;
using GeneXus.Data.ADO;
using GeneXus.Data.NTier;
using GeneXus.Data.NTier.ADO;
using GeneXus.WebControls;
using GeneXus.Http;
using GeneXus.Procedure;
using GeneXus.XML;
using GeneXus.Search;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Threading;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
namespace GeneXus.Programs.wallet.registered {
   public class getgrouppresignedbump : GXProcedure
   {
      public getgrouppresignedbump( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public getgrouppresignedbump( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( Guid aP0_groupId ,
                           string aP1_transactionId ,
                           bool aP2_finalize ,
                           out decimal aP3_bumpFee ,
                           out string aP4_bumpHex ,
                           out string aP5_bumpTxId ,
                           out GxSimpleCollection<string> aP6_spentOutpoints ,
                           out string aP7_error )
      {
         this.AV21groupId = aP0_groupId;
         this.AV33transactionId = aP1_transactionId;
         this.AV16finalize = aP2_finalize;
         this.AV10bumpFee = 0 ;
         this.AV11bumpHex = "" ;
         this.AV12bumpTxId = "" ;
         this.AV32spentOutpoints = new GxSimpleCollection<string>() ;
         this.AV15error = "" ;
         initialize();
         ExecuteImpl();
         aP3_bumpFee=this.AV10bumpFee;
         aP4_bumpHex=this.AV11bumpHex;
         aP5_bumpTxId=this.AV12bumpTxId;
         aP6_spentOutpoints=this.AV32spentOutpoints;
         aP7_error=this.AV15error;
      }

      public string executeUdp( Guid aP0_groupId ,
                                string aP1_transactionId ,
                                bool aP2_finalize ,
                                out decimal aP3_bumpFee ,
                                out string aP4_bumpHex ,
                                out string aP5_bumpTxId ,
                                out GxSimpleCollection<string> aP6_spentOutpoints )
      {
         execute(aP0_groupId, aP1_transactionId, aP2_finalize, out aP3_bumpFee, out aP4_bumpHex, out aP5_bumpTxId, out aP6_spentOutpoints, out aP7_error);
         return AV15error ;
      }

      public void executeSubmit( Guid aP0_groupId ,
                                 string aP1_transactionId ,
                                 bool aP2_finalize ,
                                 out decimal aP3_bumpFee ,
                                 out string aP4_bumpHex ,
                                 out string aP5_bumpTxId ,
                                 out GxSimpleCollection<string> aP6_spentOutpoints ,
                                 out string aP7_error )
      {
         this.AV21groupId = aP0_groupId;
         this.AV33transactionId = aP1_transactionId;
         this.AV16finalize = aP2_finalize;
         this.AV10bumpFee = 0 ;
         this.AV11bumpHex = "" ;
         this.AV12bumpTxId = "" ;
         this.AV32spentOutpoints = new GxSimpleCollection<string>() ;
         this.AV15error = "" ;
         SubmitImpl();
         aP3_bumpFee=this.AV10bumpFee;
         aP4_bumpHex=this.AV11bumpHex;
         aP5_bumpTxId=this.AV12bumpTxId;
         aP6_spentOutpoints=this.AV32spentOutpoints;
         aP7_error=this.AV15error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV10bumpFee = 0;
         AV11bumpHex = "";
         AV12bumpTxId = "";
         AV32spentOutpoints = (GxSimpleCollection<string>)(new GxSimpleCollection<string>());
         GXt_SdtWalletInfo1 = AV34walletInfo;
         new GeneXus.Programs.wallet.getwalletinfo(context ).execute( out  GXt_SdtWalletInfo1) ;
         AV34walletInfo = GXt_SdtWalletInfo1;
         AV24networkType = AV34walletInfo.gxTpr_Networktype;
         AV9all_groups_sdt.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  "gropus.enc", out  AV15error), null);
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV15error)) )
         {
            cleanup();
            if (true) return;
         }
         AV18found = false;
         AV35GXV1 = 1;
         while ( AV35GXV1 <= AV9all_groups_sdt.Count )
         {
            AV26oneGroup = ((GeneXus.Programs.wallet.registered.SdtGroup_SDT)AV9all_groups_sdt.Item(AV35GXV1));
            if ( AV26oneGroup.gxTpr_Groupid == AV21groupId )
            {
               AV19group_sdt = AV26oneGroup;
               AV18found = true;
               if (true) break;
            }
            AV35GXV1 = (int)(AV35GXV1+1);
         }
         if ( ! AV18found )
         {
            cleanup();
            if (true) return;
         }
         if ( ( ( AV19group_sdt.gxTpr_Grouptype != 30 ) && ( AV19group_sdt.gxTpr_Grouptype != 35 ) ) && ( AV19group_sdt.gxTpr_Grouptype != 60 ) && ( AV19group_sdt.gxTpr_Grouptype != 50 ) )
         {
            cleanup();
            if (true) return;
         }
         AV18found = false;
         AV36GXV2 = 1;
         while ( AV36GXV2 <= AV19group_sdt.gxTpr_Contact.Count )
         {
            AV27oneGroupContact = ((GeneXus.Programs.wallet.registered.SdtGroup_SDT_ContactItem)AV19group_sdt.gxTpr_Contact.Item(AV36GXV2));
            AV37GXV3 = 1;
            while ( AV37GXV3 <= AV27oneGroupContact.gxTpr_Musigsignatures.Count )
            {
               AV28oneMuSigSignatures = ((GeneXus.Programs.wallet.registered.SdtMuSigSignatures)AV27oneGroupContact.gxTpr_Musigsignatures.Item(AV37GXV3));
               if ( AV28oneMuSigSignatures.gxTpr_Compleated && ! String.IsNullOrEmpty(StringUtil.RTrim( AV28oneMuSigSignatures.gxTpr_Psbt)) )
               {
                  AV38GXV4 = 1;
                  while ( AV38GXV4 <= AV28oneMuSigSignatures.gxTpr_Transactions.Count )
                  {
                     AV29oneTransaction = ((GeneXus.Programs.wallet.SdtSDTAddressHistory)AV28oneMuSigSignatures.gxTpr_Transactions.Item(AV38GXV4));
                     if ( StringUtil.StrCmp(StringUtil.Trim( AV29oneTransaction.gxTpr_Senttransactionid), StringUtil.Trim( AV33transactionId)) == 0 )
                     {
                        AV18found = true;
                        if (true) break;
                     }
                     AV38GXV4 = (int)(AV38GXV4+1);
                  }
               }
               if ( AV18found )
               {
                  AV17finishedSignatures = AV28oneMuSigSignatures;
                  if (true) break;
               }
               AV37GXV3 = (int)(AV37GXV3+1);
            }
            if ( AV18found )
            {
               if (true) break;
            }
            AV36GXV2 = (int)(AV36GXV2+1);
         }
         if ( ! AV18found )
         {
            cleanup();
            if (true) return;
         }
         AV13bundle = StringUtil.Trim( AV17finishedSignatures.gxTpr_Psbt);
         if ( AV19group_sdt.gxTpr_Grouptype == 50 )
         {
            new GeneXus.Programs.wallet.registered.mapgrouptolegacyeo(context ).execute(  AV19group_sdt, out  AV20groupEO) ;
            AV25ok = AV22groupProcessor.fromsdt(AV20groupEO);
            if ( AV25ok )
            {
               AV23jsonText = AV22groupProcessor.describelegacyspend(AV13bundle, "", "", AV24networkType);
            }
         }
         else
         {
            new GeneXus.Programs.wallet.registered.mapgrouptodelegatedeo(context ).execute(  AV19group_sdt, out  AV20groupEO) ;
            AV25ok = AV14delegatedProcessor.fromsdt(AV20groupEO);
            if ( AV25ok )
            {
               AV23jsonText = AV14delegatedProcessor.describespend(AV13bundle, "", "", AV24networkType);
            }
         }
         if ( ! AV25ok )
         {
            AV15error = "We couldn't load the group";
            cleanup();
            if (true) return;
         }
         AV30spendInfo.FromJSonString(AV23jsonText, null);
         if ( ! AV30spendInfo.gxTpr_Success )
         {
            AV15error = AV30spendInfo.gxTpr_Error;
            cleanup();
            if (true) return;
         }
         if ( ! AV30spendInfo.gxTpr_Complete || ( AV30spendInfo.gxTpr_Levels.Count < 2 ) )
         {
            cleanup();
            if (true) return;
         }
         if ( StringUtil.StrCmp(StringUtil.Trim( ((GeneXus.Programs.wallet.registered.SdtDelegatedSpendInfo_levelsItem)AV30spendInfo.gxTpr_Levels.Item(1)).gxTpr_Txid), StringUtil.Trim( AV33transactionId)) != 0 )
         {
            cleanup();
            if (true) return;
         }
         AV8bumpPercent = ((GeneXus.Programs.wallet.registered.SdtDelegatedSpendInfo_levelsItem)AV30spendInfo.gxTpr_Levels.Item(2)).gxTpr_Percent;
         AV10bumpFee = ((GeneXus.Programs.wallet.registered.SdtDelegatedSpendInfo_levelsItem)AV30spendInfo.gxTpr_Levels.Item(2)).gxTpr_Feebtc;
         AV39GXV5 = 1;
         while ( AV39GXV5 <= AV17finishedSignatures.gxTpr_Transactions.Count )
         {
            AV29oneTransaction = ((GeneXus.Programs.wallet.SdtSDTAddressHistory)AV17finishedSignatures.gxTpr_Transactions.Item(AV39GXV5));
            AV32spentOutpoints.Add(StringUtil.Trim( AV29oneTransaction.gxTpr_Receivedtransactionid)+":"+StringUtil.Trim( StringUtil.Str( (decimal)(AV29oneTransaction.gxTpr_Recivedn), 10, 0)), 0);
            AV39GXV5 = (int)(AV39GXV5+1);
         }
         if ( AV16finalize )
         {
            if ( AV19group_sdt.gxTpr_Grouptype == 50 )
            {
               AV23jsonText = AV22groupProcessor.finalizelegacyspend(AV13bundle, AV8bumpPercent, AV24networkType);
            }
            else
            {
               AV23jsonText = AV14delegatedProcessor.finalizespend(AV13bundle, AV8bumpPercent, AV24networkType);
            }
            AV31spendResult.FromJSonString(AV23jsonText, null);
            if ( AV31spendResult.gxTpr_Success )
            {
               AV11bumpHex = AV31spendResult.gxTpr_Txhex;
               AV12bumpTxId = StringUtil.Trim( AV31spendResult.gxTpr_Txid);
            }
            else
            {
               AV15error = AV31spendResult.gxTpr_Error;
            }
         }
         cleanup();
      }

      public override void cleanup( )
      {
         CloseCursors();
         if ( IsMain )
         {
            context.CloseConnections();
         }
         ExitApp();
      }

      public override void initialize( )
      {
         AV11bumpHex = "";
         AV12bumpTxId = "";
         AV32spentOutpoints = new GxSimpleCollection<string>();
         AV15error = "";
         AV34walletInfo = new GeneXus.Programs.wallet.SdtWalletInfo(context);
         GXt_SdtWalletInfo1 = new GeneXus.Programs.wallet.SdtWalletInfo(context);
         AV24networkType = "";
         AV9all_groups_sdt = new GXBaseCollection<GeneXus.Programs.wallet.registered.SdtGroup_SDT>( context, "Group_SDT", "distributedcryptography");
         AV26oneGroup = new GeneXus.Programs.wallet.registered.SdtGroup_SDT(context);
         AV19group_sdt = new GeneXus.Programs.wallet.registered.SdtGroup_SDT(context);
         AV27oneGroupContact = new GeneXus.Programs.wallet.registered.SdtGroup_SDT_ContactItem(context);
         AV28oneMuSigSignatures = new GeneXus.Programs.wallet.registered.SdtMuSigSignatures(context);
         AV29oneTransaction = new GeneXus.Programs.wallet.SdtSDTAddressHistory(context);
         AV17finishedSignatures = new GeneXus.Programs.wallet.registered.SdtMuSigSignatures(context);
         AV13bundle = "";
         AV20groupEO = new GeneXus.Programs.distributedcryptographylib.SdtGroupSDT(context);
         AV22groupProcessor = new GeneXus.Programs.distributedcryptographylib.SdtGroupProcessor(context);
         AV23jsonText = "";
         AV14delegatedProcessor = new GeneXus.Programs.distributedcryptographylib.SdtDelegatedProcessor(context);
         AV30spendInfo = new GeneXus.Programs.wallet.registered.SdtDelegatedSpendInfo(context);
         AV31spendResult = new GeneXus.Programs.wallet.registered.SdtDelegatedSpendResult(context);
         /* GeneXus formulas. */
      }

      private short AV8bumpPercent ;
      private int AV35GXV1 ;
      private int AV36GXV2 ;
      private int AV37GXV3 ;
      private int AV38GXV4 ;
      private int AV39GXV5 ;
      private decimal AV10bumpFee ;
      private string AV33transactionId ;
      private string AV12bumpTxId ;
      private string AV15error ;
      private string AV24networkType ;
      private bool AV16finalize ;
      private bool AV18found ;
      private bool AV25ok ;
      private string AV11bumpHex ;
      private string AV13bundle ;
      private string AV23jsonText ;
      private Guid AV21groupId ;
      private GxSimpleCollection<string> AV32spentOutpoints ;
      private GeneXus.Programs.wallet.SdtWalletInfo AV34walletInfo ;
      private GeneXus.Programs.wallet.SdtWalletInfo GXt_SdtWalletInfo1 ;
      private GXBaseCollection<GeneXus.Programs.wallet.registered.SdtGroup_SDT> AV9all_groups_sdt ;
      private GeneXus.Programs.wallet.registered.SdtGroup_SDT AV26oneGroup ;
      private GeneXus.Programs.wallet.registered.SdtGroup_SDT AV19group_sdt ;
      private GeneXus.Programs.wallet.registered.SdtGroup_SDT_ContactItem AV27oneGroupContact ;
      private GeneXus.Programs.wallet.registered.SdtMuSigSignatures AV28oneMuSigSignatures ;
      private GeneXus.Programs.wallet.SdtSDTAddressHistory AV29oneTransaction ;
      private GeneXus.Programs.wallet.registered.SdtMuSigSignatures AV17finishedSignatures ;
      private GeneXus.Programs.distributedcryptographylib.SdtGroupSDT AV20groupEO ;
      private GeneXus.Programs.distributedcryptographylib.SdtGroupProcessor AV22groupProcessor ;
      private GeneXus.Programs.distributedcryptographylib.SdtDelegatedProcessor AV14delegatedProcessor ;
      private GeneXus.Programs.wallet.registered.SdtDelegatedSpendInfo AV30spendInfo ;
      private GeneXus.Programs.wallet.registered.SdtDelegatedSpendResult AV31spendResult ;
      private decimal aP3_bumpFee ;
      private string aP4_bumpHex ;
      private string aP5_bumpTxId ;
      private GxSimpleCollection<string> aP6_spentOutpoints ;
      private string aP7_error ;
   }

}
