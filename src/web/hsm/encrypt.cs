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
   public class encrypt : GXProcedure
   {
      public encrypt( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         IsMain = true;
         context.SetDefaultTheme("GeneXusUnanimo.UnanimoWeb", true);
      }

      public encrypt( IGxContext context )
      {
         this.context = context;
         IsMain = false;
      }

      public void execute( string aP0_message ,
                           short aP1_index ,
                           out string aP2_encryptedMessage ,
                           out int aP3_generation ,
                           out string aP4_error )
      {
         this.AV12message = aP0_message;
         this.AV8index = aP1_index;
         this.AV13encryptedMessage = "" ;
         this.AV15generation = 0 ;
         this.AV11error = "" ;
         initialize();
         ExecuteImpl();
         aP2_encryptedMessage=this.AV13encryptedMessage;
         aP3_generation=this.AV15generation;
         aP4_error=this.AV11error;
      }

      public string executeUdp( string aP0_message ,
                                short aP1_index ,
                                out string aP2_encryptedMessage ,
                                out int aP3_generation )
      {
         execute(aP0_message, aP1_index, out aP2_encryptedMessage, out aP3_generation, out aP4_error);
         return AV11error ;
      }

      public void executeSubmit( string aP0_message ,
                                 short aP1_index ,
                                 out string aP2_encryptedMessage ,
                                 out int aP3_generation ,
                                 out string aP4_error )
      {
         this.AV12message = aP0_message;
         this.AV8index = aP1_index;
         this.AV13encryptedMessage = "" ;
         this.AV15generation = 0 ;
         this.AV11error = "" ;
         SubmitImpl();
         aP2_encryptedMessage=this.AV13encryptedMessage;
         aP3_generation=this.AV15generation;
         aP4_error=this.AV11error;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXt_char1 = AV14credentials;
         new GeneXus.Programs.hsm.getcredentials(context ).execute( out  GXt_char1) ;
         AV14credentials = GXt_char1;
         AV13encryptedMessage = AV10HsmManager.encrypt(AV14credentials, AV12message, AV8index);
         AV15generation = AV10HsmManager.getlastgeneration();
         if ( String.IsNullOrEmpty(StringUtil.RTrim( AV13encryptedMessage)) )
         {
            AV11error = AV10HsmManager.getlasterror();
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
         AV13encryptedMessage = "";
         AV11error = "";
         AV14credentials = "";
         GXt_char1 = "";
         AV10HsmManager = new GeneXus.Programs.hsm.SdtHsmManager(context);
         /* GeneXus formulas. */
      }

      private short AV8index ;
      private int AV15generation ;
      private string AV11error ;
      private string AV14credentials ;
      private string GXt_char1 ;
      private string AV12message ;
      private string AV13encryptedMessage ;
      private GeneXus.Programs.hsm.SdtHsmManager AV10HsmManager ;
      private string aP2_encryptedMessage ;
      private int aP3_generation ;
      private string aP4_error ;
   }

}
