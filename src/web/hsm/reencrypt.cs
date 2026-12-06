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
namespace GeneXus.Programs.hsm {
   public class reencrypt : GXProcedure
   {
      public reencrypt( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public reencrypt( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_encryptedMessage ,
                           short aP1_index ,
                           out string aP2_newEncryptedMessage ,
                           out int aP3_generation ,
                           out string aP4_error )
      {
         this.AV10encryptedMessage = aP0_encryptedMessage;
         this.AV8index = aP1_index;
         this.AV14newEncryptedMessage = "" ;
         this.AV12generation = 0 ;
         this.AV11error = "" ;
         initialize();
         ExecuteImpl();
         aP2_newEncryptedMessage=this.AV14newEncryptedMessage;
         aP3_generation=this.AV12generation;
         aP4_error=this.AV11error;
      }

      public string executeUdp( string aP0_encryptedMessage ,
                                short aP1_index ,
                                out string aP2_newEncryptedMessage ,
                                out int aP3_generation )
      {
         execute(aP0_encryptedMessage, aP1_index, out aP2_newEncryptedMessage, out aP3_generation, out aP4_error);
         return AV11error ;
      }

      public void executeSubmit( string aP0_encryptedMessage ,
                                 short aP1_index ,
                                 out string aP2_newEncryptedMessage ,
                                 out int aP3_generation ,
                                 out string aP4_error )
      {
         this.AV10encryptedMessage = aP0_encryptedMessage;
         this.AV8index = aP1_index;
         this.AV14newEncryptedMessage = "" ;
         this.AV12generation = 0 ;
         this.AV11error = "" ;
         SubmitImpl();
         aP2_newEncryptedMessage=this.AV14newEncryptedMessage;
         aP3_generation=this.AV12generation;
         aP4_error=this.AV11error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXt_char1 = AV9credentials;
         new GeneXus.Programs.hsm.getcredentials(context ).execute( out  GXt_char1) ;
         AV9credentials = GXt_char1;
         AV14newEncryptedMessage = AV13HsmManager.reencrypt(AV9credentials, AV10encryptedMessage, AV8index);
         AV12generation = AV13HsmManager.getlastgeneration();
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV14newEncryptedMessage)) )
         {
            AV11error = AV13HsmManager.getlasterror();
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
         AV14newEncryptedMessage = "";
         AV11error = "";
         AV9credentials = "";
         GXt_char1 = "";
         AV13HsmManager = new GeneXus.Programs.hsm.SdtHsmManager(context);
         /* GeneXus formulas. */
      }

      private short AV8index ;
      private int AV12generation ;
      private string AV11error ;
      private string AV9credentials ;
      private string GXt_char1 ;
      private string AV10encryptedMessage ;
      private string AV14newEncryptedMessage ;
      private GeneXus.Programs.hsm.SdtHsmManager AV13HsmManager ;
      private string aP2_newEncryptedMessage ;
      private int aP3_generation ;
      private string aP4_error ;
   }

}
