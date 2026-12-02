FROM selenium/node-chrome:latest

USER root

COPY Selenium/install-ca.sh /opt/bin/install-ca.sh
RUN chmod +x /opt/bin/install-ca.sh

ENTRYPOINT ["/opt/bin/install-ca.sh"]