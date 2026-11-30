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
namespace GeneXus.Programs.wallet {
   public class findchangeaddress : GXProcedure
   {
      public findchangeaddress( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public findchangeaddress( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_transactionFileName ,
                           string aP1_address ,
                           out bool aP2_found ,
                           out long aP3_chain ,
                           out long aP4_index )
      {
         this.AV18transactionFileName = aP0_transactionFileName;
         this.AV8address = aP1_address;
         this.AV13found = false ;
         this.AV9chain = 0 ;
         this.AV14index = 0 ;
         initialize();
         ExecuteImpl();
         aP2_found=this.AV13found;
         aP3_chain=this.AV9chain;
         aP4_index=this.AV14index;
      }

      public long executeUdp( string aP0_transactionFileName ,
                              string aP1_address ,
                              out bool aP2_found ,
                              out long aP3_chain )
      {
         execute(aP0_transactionFileName, aP1_address, out aP2_found, out aP3_chain, out aP4_index);
         return AV14index ;
      }

      public void executeSubmit( string aP0_transactionFileName ,
                                 string aP1_address ,
                                 out bool aP2_found ,
                                 out long aP3_chain ,
                                 out long aP4_index )
      {
         this.AV18transactionFileName = aP0_transactionFileName;
         this.AV8address = aP1_address;
         this.AV13found = false ;
         this.AV9chain = 0 ;
         this.AV14index = 0 ;
         SubmitImpl();
         aP2_found=this.AV13found;
         aP3_chain=this.AV9chain;
         aP4_index=this.AV14index;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV13found = false;
         AV9chain = -1;
         AV14index = -1;
         GXt_SdtExtKeyInfo1 = AV12extKeyInfoRoot;
         new GeneXus.Programs.wallet.getextkey(context ).execute( out  GXt_SdtExtKeyInfo1) ;
         AV12extKeyInfoRoot = GXt_SdtExtKeyInfo1;
         GXt_SdtWallet2 = AV22wallet;
         new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet2) ;
         AV22wallet = GXt_SdtWallet2;
         if ( StringUtil.StrCmp(AV22wallet.gxTpr_Wallettype, "BIP44") == 0 )
         {
            AV10deserializedExtPubKey = AV12extKeyInfoRoot.gxTpr_Extended.gxTpr_Nuterpublickey;
         }
         else if ( StringUtil.StrCmp(AV22wallet.gxTpr_Wallettype, "BIP49") == 0 )
         {
            AV10deserializedExtPubKey = AV12extKeyInfoRoot.gxTpr_Extended.gxTpr_Nuterpublickeysegwitp2sh;
         }
         else if ( StringUtil.StrCmp(AV22wallet.gxTpr_Wallettype, "BIP84") == 0 )
         {
            AV10deserializedExtPubKey = AV12extKeyInfoRoot.gxTpr_Extended.gxTpr_Nuterpublickeysegwit;
         }
         else if ( StringUtil.StrCmp(AV22wallet.gxTpr_Wallettype, "BIP86") == 0 )
         {
            AV10deserializedExtPubKey = AV12extKeyInfoRoot.gxTpr_Extended.gxTpr_Nuterpublickeytaproot;
         }
         else
         {
            cleanup();
            if (true) return;
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV10deserializedExtPubKey)) || String.IsNullOrEmpty(StringUtil.RTrim( AV8address)) )
         {
            cleanup();
            if (true) return;
         }
         AV17StoredTransactions.FromJSonString(new GeneXus.Programs.wallet.readjsonencfile(context).executeUdp(  AV18transactionFileName, out  AV11error), null);
         AV16sequence = 0;
         AV20unused = 0;
         while ( ( AV20unused < 20 ) && ( AV16sequence < 100000 ) )
         {
            new GeneXus.Programs.nbitcoin.deriveoneaddressfromextpubkey(context ).execute(  AV10deserializedExtPubKey,  (long)(Math.Round(NumberUtil.Val( "1", "."), 18, MidpointRounding.ToEven)),  AV16sequence, out  AV15oneAddress, out  AV11error) ;
            if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV11error)) )
            {
               if (true) break;
            }
            if ( StringUtil.StrCmp(StringUtil.Trim( AV15oneAddress.gxTpr_Address), StringUtil.Trim( AV8address)) == 0 )
            {
               AV13found = true;
               AV9chain = (long)(Math.Round(NumberUtil.Val( "1", "."), 18, MidpointRounding.ToEven));
               AV14index = AV16sequence;
               if (true) break;
            }
            AV21used = false;
            AV23GXV1 = 1;
            while ( AV23GXV1 <= AV17StoredTransactions.gxTpr_Transaction.Count )
            {
               AV19TransactionItem = ((GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem)AV17StoredTransactions.gxTpr_Transaction.Item(AV23GXV1));
               if ( StringUtil.StrCmp(StringUtil.Trim( AV19TransactionItem.gxTpr_Scriptpubkey_address), StringUtil.Trim( AV15oneAddress.gxTpr_Address)) == 0 )
               {
                  AV21used = true;
                  if (true) break;
               }
               AV23GXV1 = (int)(AV23GXV1+1);
            }
            if ( ! AV21used )
            {
               AV20unused = (long)(AV20unused+1);
            }
            AV16sequence = (long)(AV16sequence+1);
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
         AV12extKeyInfoRoot = new GeneXus.Programs.nbitcoin.SdtExtKeyInfo(context);
         GXt_SdtExtKeyInfo1 = new GeneXus.Programs.nbitcoin.SdtExtKeyInfo(context);
         AV22wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet2 = new GeneXus.Programs.wallet.SdtWallet(context);
         AV10deserializedExtPubKey = "";
         AV17StoredTransactions = new GeneXus.Programs.wallet.SdtStoredTransactions(context);
         AV11error = "";
         AV15oneAddress = new GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem(context);
         AV19TransactionItem = new GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem(context);
         /* GeneXus formulas. */
      }

      private int AV23GXV1 ;
      private long AV9chain ;
      private long AV14index ;
      private long AV16sequence ;
      private long AV20unused ;
      private string AV18transactionFileName ;
      private string AV8address ;
      private string AV10deserializedExtPubKey ;
      private string AV11error ;
      private bool AV13found ;
      private bool AV21used ;
      private GeneXus.Programs.nbitcoin.SdtExtKeyInfo AV12extKeyInfoRoot ;
      private GeneXus.Programs.nbitcoin.SdtExtKeyInfo GXt_SdtExtKeyInfo1 ;
      private GeneXus.Programs.wallet.SdtWallet AV22wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet2 ;
      private GeneXus.Programs.wallet.SdtStoredTransactions AV17StoredTransactions ;
      private GeneXus.Programs.nbitcoin.SdtSDT_Addressess_SDT_AddressessItem AV15oneAddress ;
      private GeneXus.Programs.wallet.SdtStoredTransactions_TransactionItem AV19TransactionItem ;
      private bool aP2_found ;
      private long aP3_chain ;
      private long aP4_index ;
   }

}
