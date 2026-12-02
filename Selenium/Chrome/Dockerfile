FROM selenium/node-chrome:4.54.0

USER root

COPY Selenium/install-ca.sh /opt/bin/install-ca.sh
RUN chmod +x /opt/bin/install-ca.sh

ENTRYPOINT ["/opt/bin/install-ca.sh"]