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
   public class loginkeytaproot : GXProcedure
   {
      public loginkeytaproot( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public loginkeytaproot( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( ref GeneXus.Programs.nbitcoin.SdtKeyInfo aP0_keyInfo ,
                           out string aP1_error )
      {
         this.AV10keyInfo = aP0_keyInfo;
         this.AV8error = "" ;
         initialize();
         ExecuteImpl();
         aP0_keyInfo=this.AV10keyInfo;
         aP1_error=this.AV8error;
      }

      public string executeUdp( ref GeneXus.Programs.nbitcoin.SdtKeyInfo aP0_keyInfo )
      {
         execute(ref aP0_keyInfo, out aP1_error);
         return AV8error ;
      }

      public void executeSubmit( ref GeneXus.Programs.nbitcoin.SdtKeyInfo aP0_keyInfo ,
                                 out string aP1_error )
      {
         this.AV10keyInfo = aP0_keyInfo;
         this.AV8error = "" ;
         SubmitImpl();
         aP0_keyInfo=this.AV10keyInfo;
         aP1_error=this.AV8error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV8error = "";
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV10keyInfo.gxTpr_Privatekey)) )
         {
            AV8error = "No login key";
            cleanup();
            if (true) return;
         }
         GXt_SdtWallet1 = AV12wallet;
         new GeneXus.Programs.wallet.getwallet(context ).execute( out  GXt_SdtWallet1) ;
         AV12wallet = GXt_SdtWallet1;
         AV9keyCreate.gxTpr_Createkeytype = 30;
         AV9keyCreate.gxTpr_Createtext = AV10keyInfo.gxTpr_Privatekey;
         AV9keyCreate.gxTpr_Networktype = AV12wallet.gxTpr_Networktype;
         AV9keyCreate.gxTpr_Addresstype = 3;
         GXt_char2 = AV8error;
         new GeneXus.Programs.nbitcoin.createkey(context ).execute(  AV9keyCreate,  "", out  AV11taprootKeyInfo, out  GXt_char2) ;
         AV8error = GXt_char2;
         AV9keyCreate.gxTpr_Createtext = "";
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV8error)) )
         {
            AV10keyInfo = AV11taprootKeyInfo;
         }
         AV11taprootKeyInfo = new GeneXus.Programs.nbitcoin.SdtKeyInfo(context);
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
         AV8error = "";
         AV12wallet = new GeneXus.Programs.wallet.SdtWallet(context);
         GXt_SdtWallet1 = new GeneXus.Programs.wallet.SdtWallet(context);
         AV9keyCreate = new GeneXus.Programs.nbitcoin.SdtKeyCreate(context);
         GXt_char2 = "";
         AV11taprootKeyInfo = new GeneXus.Programs.nbitcoin.SdtKeyInfo(context);
         /* GeneXus formulas. */
      }

      private string AV8error ;
      private string GXt_char2 ;
      private GeneXus.Programs.nbitcoin.SdtKeyInfo AV10keyInfo ;
      private GeneXus.Programs.nbitcoin.SdtKeyInfo aP0_keyInfo ;
      private GeneXus.Programs.wallet.SdtWallet AV12wallet ;
      private GeneXus.Programs.wallet.SdtWallet GXt_SdtWallet1 ;
      private GeneXus.Programs.nbitcoin.SdtKeyCreate AV9keyCreate ;
      private GeneXus.Programs.nbitcoin.SdtKeyInfo AV11taprootKeyInfo ;
      private string aP1_error ;
   }

}
