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
   public class setlogindistcrypt : GXProcedure
   {
      public setlogindistcrypt( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public setlogindistcrypt( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( )
      {
         initialize();
         ExecuteImpl();
      }

      public void executeSubmit( )
      {
         SubmitImpl();
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXt_SdtExtKeyInfo1 = AV12extKeyInfo;
         new GeneXus.Programs.wallet.getextkey(context ).execute( out  GXt_SdtExtKeyInfo1) ;
         AV12extKeyInfo = GXt_SdtExtKeyInfo1;
         GXt_char2 = AV11error;
         new GeneXus.Programs.nbitcoin.derivehardenedkeyinfo(context ).execute(  AV12extKeyInfo.gxTpr_Extended.gxTpr_Privatekeytaproot,  StringUtil.Trim( "1000'")+"/0'", out  AV8keyInfo, out  GXt_char2) ;
         AV11error = GXt_char2;
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV11error)) )
         {
            new GeneXus.Programs.wallet.loginkeytaproot(context ).execute( ref  AV8keyInfo, out  AV11error) ;
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV11error)) )
         {
            AV9WebSession.Set("LoginDistCryptKey", AV8keyInfo.ToJSonString(false, true));
         }
         else
         {
            AV9WebSession.Set("LoginDistCryptKey", "");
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
         AV12extKeyInfo = new GeneXus.Programs.nbitcoin.SdtExtKeyInfo(context);
         GXt_SdtExtKeyInfo1 = new GeneXus.Programs.nbitcoin.SdtExtKeyInfo(context);
         AV11error = "";
         GXt_char2 = "";
         AV8keyInfo = new GeneXus.Programs.nbitcoin.SdtKeyInfo(context);
         AV9WebSession = context.GetSession();
         /* GeneXus formulas. */
      }

      private string AV11error ;
      private string GXt_char2 ;
      private IGxSession AV9WebSession ;
      private GeneXus.Programs.nbitcoin.SdtExtKeyInfo AV12extKeyInfo ;
      private GeneXus.Programs.nbitcoin.SdtExtKeyInfo GXt_SdtExtKeyInfo1 ;
      private GeneXus.Programs.nbitcoin.SdtKeyInfo AV8keyInfo ;
   }

}
